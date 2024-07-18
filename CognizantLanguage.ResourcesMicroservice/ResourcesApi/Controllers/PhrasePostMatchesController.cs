using Application.Abstractions;
using Application.DTOs.Incoming;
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
        public async Task<IActionResult> GetByPostIdAsync(Guid id)
        {
            var post = await _phrasePostMatchesService.GetMatchesByPostIdAsync(id);
            return Ok(post);
        }
    }
}
