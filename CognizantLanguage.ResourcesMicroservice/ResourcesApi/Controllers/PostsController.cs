using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.RequestParameters;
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

        [HttpPost("")]
        public async Task<IActionResult> CreateAsync([FromBody] PostIncomingDto incomingDto)
        {
            var postId = await _postsService.CreatePostAsync(incomingDto);
            return Created("", postId);
        }

        [HttpGet("search")]
        public async Task<IActionResult> GetAsync([FromQuery] PostParameters parameters)
        {
            var posts = await _postsService.GetPostsAsync(parameters);
            return Ok(posts);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var post = await _postsService.GetPostByIdAsync(id);
            return Ok(post);
        }

        [HttpGet("{id:guid}/content/items")]
        public async Task<IActionResult> GetPostContentItemsByUrlAsync(Guid id)
        {
             var postContentItems = await _postsService.GetPostContentItemsByUrlAsync(id);
            return Ok(postContentItems);
        }

        [HttpGet("external/content/items")]
        public async Task<IActionResult> GetExternalPostContentItemsByUrlAsync([FromQuery] string url)
        {
            var postContentItems = await _postsService.GetExternalPostContentItemsByUrlAsync(url);
            return Ok(postContentItems);
        }
    }
}
