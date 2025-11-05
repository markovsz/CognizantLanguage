using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Models;
using Domain.RequestParameters;

namespace Application.Services;

public class PostsService : IPostsService
{
	private IPostsRepository _postsRepository;
    private IResourceApisManager _resourceApisManager;
    private IResourcesRepository _resourcesRepository;
    private IUrlManipulationService _urlManipulationService;
    private IMapper _mapper;

	public PostsService(
        IPostsRepository postsRepository,
        IResourceApisManager resourceApisManager,
        IResourcesRepository resourcesRepository,
        IUrlManipulationService urlManipulationService,
        IMapper mapper)
	{
		_postsRepository = postsRepository;
        _resourceApisManager = resourceApisManager;
        _resourcesRepository = resourcesRepository;
        _urlManipulationService = urlManipulationService;
        _mapper = mapper;
	}

    public async Task<Guid> CreatePostAsync(PostIncomingDto incomingDto, Guid userId)
    {
        var mappedPost = _mapper.Map<Post>(incomingDto);
        mappedPost.Id = Guid.NewGuid();
        mappedPost.UserId = userId;

        var resourceSite = _urlManipulationService.GetResourceSiteByUrl(incomingDto.SourceUrl);
        var resource = await _resourcesRepository.GetByNameAsync(Enum.GetName(resourceSite));
        mappedPost.ResourceId = resource.Id;
        var postContent = await _resourceApisManager.GetPostContentAsync(incomingDto.SourceUrl, resourceSite);
        mappedPost.Content = postContent;

        await _postsRepository.CreateAsync(mappedPost);
        
        return mappedPost.Id;
    }

    public async Task DeletePostByIdAsync(Guid id, Guid userId)
    {
        var post = await _postsRepository.GetByIdAsync(id);
        if (post is null)
            throw new NotFoundException("entity with such an id is not found");

        if (post.UserId != userId)
            throw new ForbidException("user id doesn't match post's user id");

        await _postsRepository.DeleteByIdAsync(id);
    }

    public async Task<PaginatedListModel<PostOutgoingDto>> GetPostsAsync(PostParameters parameters)
    {
        var posts = await _postsRepository.GetAsync(parameters);
        var mappedPosts = _mapper.Map<IEnumerable<PostOutgoingDto>>(posts);

        var postsCount = await _postsRepository.GetCountAsync(parameters);

        var paginatedPosts = new PaginatedListModel<PostOutgoingDto>()
        {
            List = mappedPosts,
            Page = parameters.Page,
            PageSize = parameters.Size,
            Count = postsCount
        };

        return paginatedPosts;
    }

    public async Task<PostOutgoingDto> GetPostByIdAsync(Guid id, Guid userId)
    {
        var post = await _postsRepository.GetByIdAsync(id);

        if (post is null)
            throw new NotFoundException("entity with such an id is not found");

        if (post.UserId != userId)
            throw new ForbidException("user id doesn't match post's user id");

        var mappedPost = _mapper.Map<PostOutgoingDto>(post);
        return mappedPost;
    }

    private IEnumerable<PostContentItemOutgoingDto> SplitContentIntoItems(string content)
    {
        var contentItemsList = new List<PostContentItemOutgoingDto>();

        string word = "";
        int pos = 1;
        foreach (var symb in content)
        {
            if (symb == ' ' || symb == ',' || symb == '.' || symb == '(' || symb == ')' || symb == '/')
            {
                if (word.Length > 0) contentItemsList.Add(new() { Position = pos++, Value = word });
                contentItemsList.Add(new() { Position = pos++, Value = symb.ToString() });
                word = "";
            }
            else
            {
                word += symb;
            }
        }
        contentItemsList.Add(new() { Position = pos, Value = word });

        return contentItemsList;
    }

    public async Task<PostContentItemsOutgoingDto> GetPostContentItemsByUrlAsync(Guid id, Guid userId) 
    {
        var post = await _postsRepository.GetByIdAsync(id);

        if (post is null)
            throw new NotFoundException("entity with such an id was not found");

        if (post.UserId != userId)
            throw new ForbidException("user id doesn't match post's user id");

        var contentItemsList = SplitContentIntoItems(post.Content);

        var contentItemsDto = new PostContentItemsOutgoingDto();
        contentItemsDto.Items = contentItemsList;
        contentItemsDto.ResourceName = post.ResourceName;

        return contentItemsDto;
    }

    public async Task<PostContentItemsOutgoingDto> GetExternalPostContentItemsByUrlAsync(string url)
    {
        var resourceSite = _urlManipulationService.GetResourceSiteByUrl(url);

        var content = await _resourceApisManager.GetPostContentAsync(url, resourceSite);

        var contentItemsList = SplitContentIntoItems(content);

        var contentItemsDto = new PostContentItemsOutgoingDto();
        contentItemsDto.Items = contentItemsList;
        contentItemsDto.ResourceName = Enum.GetName(resourceSite);

        return contentItemsDto;
    }
}
