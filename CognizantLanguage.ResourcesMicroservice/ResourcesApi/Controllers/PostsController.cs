using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.Enums;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResourcesApi.Filters;

namespace ResourcesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostsService _postsService;

        public PostsController(IPostsService postsService)
        {
            _postsService = postsService;
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpPost("")]
        public async Task<IActionResult> CreateAsync([FromBody] PostIncomingDto incomingDto, Guid? userId)
        {
            var postId = await _postsService.CreatePostAsync(incomingDto, userId.Value);
            return Created("", postId);
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("search")]
        public async Task<IActionResult> GetAsync([FromQuery] PostParameters parameters, Guid? userId)
        {
            parameters.UserId = userId;
            var posts = await _postsService.GetPostsAsync(parameters);
            return Ok(posts);
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetByIdAsync(Guid id, Guid? userId)
        {
            var post = await _postsService.GetPostByIdAsync(id, userId.Value);
            return Ok(post);
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id:guid}/content/items")]
        public async Task<IActionResult> GetPostContentItemsByUrlAsync(Guid id, Guid? userId)
        {
             var postContentItems = await _postsService.GetPostContentItemsByUrlAsync(id, userId.Value);
            return Ok(postContentItems);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("external/content/items")]
        public async Task<IActionResult> GetExternalPostContentItemsByUrlAsync([FromQuery] string url)
        {
            var postContentItems = await _postsService.GetExternalPostContentItemsByUrlAsync(url);
            return Ok(postContentItems);
        }
    }
}
