using Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhraseTypesController : ControllerBase
    {
        private readonly IPhraseTypesService _phraseTypesService;

        public PhraseTypesController(IPhraseTypesService phraseTypesService)
        {
            _phraseTypesService = phraseTypesService;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetPhrasesAsync()
        {
            var phrases = await _phraseTypesService.GetAsync();
            return Ok(phrases);
        }
    }
}
