using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Mvc;

namespace ResourcesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhrasePostMatchesController : ControllerBase
    {
        private readonly IPhrasePostMatchesService _phrasePostMatchesService;

        public PhrasePostMatchesController(IPhrasePostMatchesService phrasePostMatchesService)
        {
            _phrasePostMatchesService = phrasePostMatchesService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateAsync([FromBody] PhrasePostMatchIncomingDto incomingDto)
        {
            var postId = await _phrasePostMatchesService.CreateMatchAsync(incomingDto);
            return Created(postId.ToString(), "");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var post = await _phrasePostMatchesService.GetMatchByIdAsync(id);
            return Ok(post);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAsync([FromQuery] PhrasePostMatchParameters requestParams)
        {
            var posts = await _phrasePostMatchesService.GetMatchesAsync(requestParams);
            return Ok(posts);
        }
    }
}
