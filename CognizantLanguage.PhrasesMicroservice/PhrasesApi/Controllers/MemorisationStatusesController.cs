using Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemorisationStatusesController : ControllerBase
    {
        private readonly IMemorisationStatusesService _memorisationStatusesService;

        public MemorisationStatusesController(IMemorisationStatusesService memorisationStatusesService)
        {
            _memorisationStatusesService = memorisationStatusesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMemorisationStatusesAsync()
        {
            var statuses = await _memorisationStatusesService.GetAsync();
            return Ok(statuses);
        }
    }
}
