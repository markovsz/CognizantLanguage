using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/phrases/translated")]
    [ApiController]
    public class TranslatedPhrasesController : ControllerBase
    {
        private readonly ITranslatedPhrasesService _translatedPhrasesService;

        public TranslatedPhrasesController(
            ITranslatedPhrasesService translatedPhrasesService)
        {
            _translatedPhrasesService = translatedPhrasesService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePhraseAsync([FromBody] TranslatedPhraseIncomingDto incomingDto)
        {
            var phraseId = await _translatedPhrasesService.CreateAsync(incomingDto);
            return Created("", new {id = phraseId});
        }

        [HttpGet]
        public async Task<IActionResult> GetPhrasesAsync([FromQuery] TranslatedPhraseParams parameters)
        {
            var phrases = await _translatedPhrasesService.GetAsync(parameters);
            return Ok(phrases);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPhraseByIdAsync(Guid id)
        {
            var phraseId = await _translatedPhrasesService.GetByIdAsync(id);
            return Ok(phraseId);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeletePhraseByIdAsync(Guid id)
        {
            await _translatedPhrasesService.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}
