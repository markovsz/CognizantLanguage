using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Models;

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

    public async Task<Guid> CreatePostAsync(PostIncomingDto incomingDto)
    {
        var mappedPost = _mapper.Map<Post>(incomingDto);
        mappedPost.Id = Guid.NewGuid();

        var resourceSite = _urlManipulationService.GetResourceSiteByUrl(incomingDto.SourceUrl);
        var resource = await _resourcesRepository.GetByNameAsync(Enum.GetName(resourceSite));
        mappedPost.ResourceId = resource.Id;
        var postContent = await _resourceApisManager.GetPostContentAsync(incomingDto.SourceUrl, resourceSite);
        mappedPost.Content = postContent;

        await _postsRepository.CreateAsync(mappedPost);
        
        return mappedPost.Id;
    }

    public async Task DeletePostByIdAsync(Guid id)
    {
        await _postsRepository.DeleteByIdAsync(id);
    }

    public async Task<IEnumerable<PostOutgoingDto>> GetPostsAsync()
    {
        var posts = await _postsRepository.GetAsync();
        var mappedPosts = _mapper.Map<IEnumerable<PostOutgoingDto>>(posts);
        return mappedPosts;
    }

    public async Task<PostOutgoingDto> GetPostByIdAsync(Guid id)
    {
        var post = await _postsRepository.GetByIdAsync(id);
        var mappedPost = _mapper.Map<PostOutgoingDto>(post);
        return mappedPost;
    }
}
