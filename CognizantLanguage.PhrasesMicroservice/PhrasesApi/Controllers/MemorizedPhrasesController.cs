using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/phrases/memorized")]
    [ApiController]
    public class MemorizedPhrasesController : ControllerBase
    {
        private readonly IMemorizedPhrasesService _memorizedPhrasesService;

        public MemorizedPhrasesController(IMemorizedPhrasesService memorizedPhrasesService)
        {
            _memorizedPhrasesService = memorizedPhrasesService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] MemorizedPhraseIncomingDto incomingDto)
        {
            var phraseId = await _memorizedPhrasesService.CreateAsync(incomingDto);
            return Created("", new {id = phraseId});
        }

        [HttpGet]
        public async Task<IActionResult> GetPhrasesAsync([FromQuery] MemorizedPhraseParams parameters)
        {
            var phrases = await _memorizedPhrasesService.GetAsync(parameters);
            return Ok(phrases);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPhraseByIdAsync(Guid id)
        {
            var phraseId = await _memorizedPhrasesService.GetByIdAsync(id);
            return Ok(phraseId);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeletePhraseByIdAsync(Guid id)
        {
            await _memorizedPhrasesService.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}
