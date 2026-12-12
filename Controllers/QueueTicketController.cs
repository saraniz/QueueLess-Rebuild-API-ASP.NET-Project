using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using QueueLess.Services;
using QueueLess.DTOs.QueueTicket;

namespace QueueLess.Controllers
{
    // QueueTicketController — Handles HTTP requests for queue ticket management
    // [ApiController] enables REST API behaviors (automatic 400 on model validation failure)
    // [Route("api/[controller]")] sets the URL prefix to api/queueticket
    // [Authorize] requires a valid JWT token for all endpoints in this controller
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QueueTicketController : ControllerBase
    {
        private readonly IQueueTicketService _queueTicketService; // Service layer — handles ticket business logic

        // Dependency injection constructor — receives IQueueTicketService from the DI container
        public QueueTicketController(IQueueTicketService queueTicketService)
        {
            _queueTicketService = queueTicketService;
        }

        // GET: api/queueticket
        // Returns all queue tickets from the database
        [HttpGet]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _queueTicketService.GetAllTicketsAsync();
            return Ok(tickets);
        }

        // GET: api/queueticket/{id}
        // Returns a single ticket by its ID, or 404 if not found
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var ticket = await _queueTicketService.GetTicketByIdAsync(id);

            if (ticket == null)
            {
                return NotFound(new { message = "Ticket not found." });
            }

            return Ok(ticket);
        }

        // POST: api/queueticket
        // Creates a new queue ticket from the request body
        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] CreateQueueTicketDto dto)
        {
            // [FromBody] tells ASP.NET Core to deserialize the JSON request body into CreateQueueTicketDto
            var created = await _queueTicketService.CreateTicketAsync(dto);
            return Ok(created);
        }

        // PUT: api/queueticket/{id}/status
        // Updates a ticket's status (Waiting, Serving, Completed, Cancelled)
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateTicketStatus(int id, [FromBody] UpdateQueueTicketStatusDto dto)
        {
            var updated = await _queueTicketService.UpdateTicketStatusAsync(id, dto);

            if (updated == null)
            {
                return NotFound(new { message = "Ticket not found." });
            }

            return Ok(updated);
        }

        // DELETE: api/queueticket/{id}
        // Deletes a ticket by its ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var deleted = await _queueTicketService.DeleteTicketAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Ticket not found." });
            }

            return Ok(new { message = "Ticket deleted successfully." });
        }
    }
}
