using Application.Abstractions;
using Application.DTOs.Incoming;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhrasesController : ControllerBase
    {
        private readonly IPhrasesService _phrasesService;

        public PhrasesController(IPhrasesService phrasesService)
        {
            _phrasesService = phrasesService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePhraseAsync([FromBody] PhraseIncomingDto incomingDto)
        {
            var phraseId = await _phrasesService.CreateAsync(incomingDto);
            return Created("", new {id = phraseId});
        }

        [HttpGet]
        public async Task<IActionResult> GetPhrasesAsync()
        {
            var phraseId = await _phrasesService.GetAsync();
            return Ok(phraseId);
        }

        [HttpGet("{id}", Name = "GetPhraseById")]
        public async Task<IActionResult> GetPhraseByIdAsync([FromQuery] Guid id)
        {
            var phraseId = await _phrasesService.GetByIdAsync(id);
            return Ok(phraseId);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePhraseByIdAsync([FromQuery] Guid id, [FromBody] PhraseUpdateDto incomingDto)
        {
            await _phrasesService.UpdateAsync(id, incomingDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhraseByIdAsync([FromQuery] Guid id)
        {
            await _phrasesService.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}
