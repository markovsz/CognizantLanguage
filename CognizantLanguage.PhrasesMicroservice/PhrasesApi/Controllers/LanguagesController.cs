using Application.Abstractions;
using Application.DTOs.Incoming;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguagesController : ControllerBase
    {
        private readonly ILanguagesService _languagesService;
        private readonly ITranslationApiManager _translationApiManager;

        public LanguagesController(
            ILanguagesService languagesService,
            ITranslationApiManager translationApiManager)
        {
            _languagesService = languagesService;
            _translationApiManager = translationApiManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetLanguagesAsync()
        {
            var phrases = await _languagesService.GetAsync();
            return Ok(phrases);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetLanguageByIdAsync([FromQuery] Guid id)
        {
            var phraseId = await _languagesService.GetByIdAsync(id);
            return Ok(phraseId);
        }

        [HttpPost("detect")]
        public async Task<IActionResult> GetDetectedLanguageAsync([FromBody] DetectLanguageIncomingDto incomingDto)
        {
            var sources = await _translationApiManager.DetectLanguageAsync(incomingDto);
            return Ok(sources);
        }
    }
}
