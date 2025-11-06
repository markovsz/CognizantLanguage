using Application.Abstractions;
using Domain.Enums;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet]
        public async Task<IActionResult> FindPhraseByContentAsync(PhraseParams parameters)
        {
            var phrase = await _phrasesService.GetAsync(parameters);
            return Ok(phrase);
        }
    }
}
