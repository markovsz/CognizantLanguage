using Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguagesController : ControllerBase
    {
        private readonly ILanguagesService _languagesService;

        public LanguagesController(ILanguagesService languagesService)
        {
            _languagesService = languagesService;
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
    }
}
