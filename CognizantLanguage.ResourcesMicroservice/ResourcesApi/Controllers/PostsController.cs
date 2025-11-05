using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.Enums;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpPost("")]
        public async Task<IActionResult> CreateAsync([FromBody] PostIncomingDto incomingDto)
        {
            var postId = await _postsService.CreatePostAsync(incomingDto);
            return Created("", postId);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("search")]
        public async Task<IActionResult> GetAsync([FromQuery] PostParameters parameters)
        {
            var posts = await _postsService.GetPostsAsync(parameters);
            return Ok(posts);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var post = await _postsService.GetPostByIdAsync(id);
            return Ok(post);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id:guid}/content/items")]
        public async Task<IActionResult> GetPostContentItemsByUrlAsync(Guid id)
        {
             var postContentItems = await _postsService.GetPostContentItemsByUrlAsync(id);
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
