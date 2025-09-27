using Application.Abstractions;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/phrases")]
    [ApiController]
    public class PhrasesController : ControllerBase
    {
        private readonly IPhrasesService _phrasesService;

        public PhrasesController(
            IPhrasesService phrasesService)
        {
            _phrasesService = phrasesService;
        }

        [HttpGet]
        public async Task<IActionResult> FindPhraseByContentAsync(PhraseParams parameters)
        {
            var phrase = await _phrasesService.GetAsync(parameters);
            return Ok(phrase);
        }
    }
}
