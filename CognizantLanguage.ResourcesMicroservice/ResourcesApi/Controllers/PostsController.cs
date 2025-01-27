using Application.Abstractions;
using Application.DTOs.Incoming;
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

        [HttpGet("")]
        public async Task<IActionResult> GetAsync()
        {
            var posts = await _postsService.GetPostsAsync();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var post = await _postsService.GetPostByIdAsync(id);
            return Ok(post);
        }

        [HttpGet("external/content/items")]
        public async Task<IActionResult> GetPostContentItemsByUrlAsync([FromQuery] string url)
        {
            var postContentItems = await _postsService.GetPostContentItemsByUrlAsync(url);
            return Ok(postContentItems);
        }
    }
}
