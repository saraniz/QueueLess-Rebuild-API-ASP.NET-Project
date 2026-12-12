using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using QueueLess.Services;
using QueueLess.DTOs.Service;

namespace QueueLess.Controllers
{
    // ServiceController — Handles HTTP requests for service management
    // [ApiController] enables REST API behaviors (automatic 400 on model validation failure)
    // [Route("api/[controller]")] sets the URL prefix to api/service
    // [Authorize] requires a valid JWT token for all endpoints in this controller
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _serviceService; // Service layer — handles business logic

        // Dependency injection constructor — receives IServiceService from the DI container
        public ServiceController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        // GET: api/service
        // Returns all services from the database
        [HttpGet]
        public async Task<IActionResult> GetAllServices()
        {
            var services = await _serviceService.GetAllServicesAsync();
            return Ok(services);
        }

        // GET: api/service/{id}
        // Returns a single service by its ID, or 404 if not found
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceById(int id)
        {
            var service = await _serviceService.GetServiceByIdAsync(id);

            if (service == null)
            {
                return NotFound(new { message = "Service not found." });
            }

            return Ok(service);
        }

        // POST: api/service
        // Creates a new service from the request body
        [HttpPost]
        public async Task<IActionResult> CreateService([FromBody] CreateServiceDto dto)
        {
            // [FromBody] tells ASP.NET Core to deserialize the JSON request body into CreateServiceDto
            var created = await _serviceService.CreateServiceAsync(dto);
            return Ok(created);
        }

        // PUT: api/service/{id}
        // Updates an existing service by its ID
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateService(int id, [FromBody] UpdateServiceDto dto)
        {
            var updated = await _serviceService.UpdateServiceAsync(id, dto);

            if (updated == null)
            {
                return NotFound(new { message = "Service not found." });
            }

            return Ok(updated);
        }

        // DELETE: api/service/{id}
        // Deletes a service by its ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var deleted = await _serviceService.DeleteServiceAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Service not found." });
            }

            return Ok(new { message = "Service deleted successfully." });
        }
    }
}
