using QueueLess.DTOs.QueueTicket;
using QueueLess.Models;

namespace QueueLess.Services
{
    // IQueueTicketService — Interface contract for queue ticket operations
    // Defines what the QueueTicketService must do without specifying how.
    // Follows the same pattern as IAuthService and IServiceService.

    public interface IQueueTicketService
    {
        // Get all queue tickets from the database
        Task<List<QueueTicketDto>> GetAllTicketsAsync();

        // Get a single ticket by its ID
        // Returns null if the ticket doesn't exist
        Task<QueueTicketDto?> GetTicketByIdAsync(int id);

        // Create a new queue ticket
        Task<QueueTicketDto> CreateTicketAsync(CreateQueueTicketDto dto);

        // Update a ticket's status (Waiting, Serving, Completed, Cancelled)
        // Returns null if the ticket doesn't exist
        Task<QueueTicketDto?> UpdateTicketStatusAsync(int id, UpdateQueueTicketStatusDto dto);

        // Delete a ticket by its ID
        // Returns true if deleted, false if not found
        Task<bool> DeleteTicketAsync(int id);
    }
}
