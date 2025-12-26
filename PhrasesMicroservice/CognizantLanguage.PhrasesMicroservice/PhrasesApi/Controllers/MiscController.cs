using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PhrasesApi.Controllers
{
    [ApiController]
    public class MiscController : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("/health")]
        public IActionResult Healthcheck()
        {
            return Ok();
        }
    }
}
