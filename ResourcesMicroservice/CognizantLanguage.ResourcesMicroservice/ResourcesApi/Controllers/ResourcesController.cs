using Application.Abstractions;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("")]
        public async Task<IActionResult> GetAsync()
        {
            var resources = await _resourcesService.GetResourcesAsync();
            return Ok(resources);
        }

        [Authorize(Roles = $"{nameof(UserRole.User)}")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var resource = await _resourcesService.GetResourceByIdAsync(id);
            return Ok(resource);
        }
    }
}
