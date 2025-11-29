using Application.Abstractions;
using Application.DTOs.Incoming;
using Domain.Enums;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhrasesApi.Filters;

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

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] MemorizedPhraseIncomingDto incomingDto, Guid userId)
        {
            var phraseId = await _memorizedPhrasesService.CreateAsync(incomingDto, userId);
            return Created("", new {id = phraseId});
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet]
        public async Task<IActionResult> GetPhrasesAsync([FromQuery] MemorizedPhraseParams parameters, Guid userId)
        {
            parameters.UserId = userId;
            var phrases = await _memorizedPhrasesService.GetAsync(parameters);
            return Ok(phrases);
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPhraseByIdAsync(Guid id, Guid userId)
        {
            var phraseId = await _memorizedPhrasesService.GetByIdAsync(id, userId);
            return Ok(phraseId);
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpPost("{id:guid}/stage")]
        public async Task<IActionResult> SetNewPhraseStage(Guid id, Guid userId)
        {
            await _memorizedPhrasesService.SetNewPhraseStageAsync(id, userId);
            return NoContent();
        }

        [ServiceFilter(typeof(ExtractUserIdFilter))]
        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeletePhraseByIdAsync(Guid id, Guid userId)
        {
            await _memorizedPhrasesService.DeleteByIdAsync(id, userId);
            return NoContent();
        }
    }
}
