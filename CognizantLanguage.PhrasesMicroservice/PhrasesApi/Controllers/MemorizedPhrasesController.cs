using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.Enums;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] MemorizedPhraseIncomingDto incomingDto)
        {
            var phraseId = await _memorizedPhrasesService.CreateAsync(incomingDto);
            return Created("", new {id = phraseId});
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet]
        public async Task<IActionResult> GetPhrasesAsync([FromQuery] MemorizedPhraseParams parameters)
        {
            var phrases = await _memorizedPhrasesService.GetAsync(parameters);
            return Ok(phrases);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPhraseByIdAsync(Guid id)
        {
            var phraseId = await _memorizedPhrasesService.GetByIdAsync(id);
            return Ok(phraseId);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeletePhraseByIdAsync(Guid id)
        {
            await _memorizedPhrasesService.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}
