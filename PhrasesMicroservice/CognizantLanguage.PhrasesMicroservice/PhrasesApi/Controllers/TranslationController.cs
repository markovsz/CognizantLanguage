using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/translation")]
    [ApiController]
    public class TranslationController : ControllerBase
    {
        private readonly ITranslationApiManager _translationApiManager;
        private readonly ITranslationSourceService _translationSourceService;

        public TranslationController(
            ITranslationApiManager translationApiManager, 
            ITranslationSourceService translationSourceService)
        {
            _translationApiManager = translationApiManager;
            _translationSourceService = translationSourceService;
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpPost]
        public async Task<IActionResult> TranslateAsync([FromBody] TextTranslationIncomingDto incomingDto)
        {
            var translation = await _translationApiManager.TranslateAsync(incomingDto);
            return Ok(translation);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("sources")]
        public async Task<IActionResult> GetTranslatorsAsync()
        {
            var sources = await _translationSourceService.GetAsync();
            return Ok(sources);
        }
    }
}
