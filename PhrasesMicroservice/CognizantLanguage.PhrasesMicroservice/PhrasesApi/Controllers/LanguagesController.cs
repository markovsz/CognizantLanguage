using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet]
        public async Task<IActionResult> GetLanguagesAsync()
        {
            var phrases = await _languagesService.GetAsync();
            return Ok(phrases);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetLanguageByIdAsync(Guid id)
        {
            var phraseId = await _languagesService.GetByIdAsync(id);
            return Ok(phraseId);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpPost("detect")]
        public async Task<IActionResult> GetDetectedLanguageAsync([FromBody] DetectLanguageIncomingDto incomingDto)
        {
            var sources = await _translationApiManager.DetectLanguageAsync(incomingDto);
            return Ok(sources);
        }
    }
}
