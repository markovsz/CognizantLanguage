using Application.Abstractions;
using Application.DTOs.Incoming;
using Microsoft.AspNetCore.Mvc;

namespace ResourcesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourcesService _resourcesService;

        public ResourcesController(IResourcesService resourcesService)
        {
            _resourcesService = resourcesService;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAsync()
        {
            var resources = await _resourcesService.GetResourcesAsync();
            return Ok(resources);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var resource = await _resourcesService.GetResourceByIdAsync(id);
            return Ok(resource);
        }
    }
}
