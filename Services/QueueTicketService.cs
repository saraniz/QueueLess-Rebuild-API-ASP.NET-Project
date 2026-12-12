using QueueLess.Data;
using QueueLess.DTOs.QueueTicket;
using QueueLess.Models;
using Microsoft.EntityFrameworkCore;

namespace QueueLess.Services
{
    // QueueTicketService — Implements IQueueTicketService with actual business logic
    // Uses AppDbContext to query and save QueueTicket entities to the database.
    // Follows the same dependency injection pattern as ServiceService and AuthUser.

    public class QueueTicketService : IQueueTicketService
    {
        private readonly AppDbContext _context; // EF Core database context — used to query and save tickets

        // Dependency injection constructor — receives AppDbContext from the DI container
        public QueueTicketService(AppDbContext context)
        {
            _context = context;
        }

        // GET all tickets
        // Retrieves all QueueTicket records from the database and maps them to QueueTicketDto
        public async Task<List<QueueTicketDto>> GetAllTicketsAsync()
        {
            return await _context.QueueTickets
                .Select(t => new QueueTicketDto
                {
                    TicketId = t.TicketId,
                    TicketNum = t.TicketNum,
                    UserId = t.UserId,
                    ServiceId = t.ServiceId,
                    TicketStatus = t.TicketStatus.ToString(),
                    CreatedAt = t.CreatedAt,
                    CalledAt = t.CalledAt,
                    CompletedAt = t.CompletedAt
                })
                .ToListAsync();
        }

        // GET ticket by ID
        // Finds a single ticket by its primary key; returns null if not found
        public async Task<QueueTicketDto?> GetTicketByIdAsync(int id)
        {
            var ticket = await _context.QueueTickets.FindAsync(id);

            if (ticket == null)
            {
                return null;
            }

            return new QueueTicketDto
            {
                TicketId = ticket.TicketId,
                TicketNum = ticket.TicketNum,
                UserId = ticket.UserId,
                ServiceId = ticket.ServiceId,
                TicketStatus = ticket.TicketStatus.ToString(),
                CreatedAt = ticket.CreatedAt,
                CalledAt = ticket.CalledAt,
                CompletedAt = ticket.CompletedAt
            };
        }

        // POST create ticket
        // Maps CreateQueueTicketDto to a QueueTicket entity, saves it, and returns the created QueueTicketDto
        public async Task<QueueTicketDto> CreateTicketAsync(CreateQueueTicketDto dto)
        {
            var ticket = new QueueTicket
            {
                TicketNum = dto.TicketNum,
                UserId = dto.UserId,
                ServiceId = dto.ServiceId,
                TicketStatus = Status.Waiting, // New tickets always start in Waiting status
                CreatedAt = DateTime.UtcNow
            };

            _context.QueueTickets.Add(ticket);
            await _context.SaveChangesAsync();

            return new QueueTicketDto
            {
                TicketId = ticket.TicketId,
                TicketNum = ticket.TicketNum,
                UserId = ticket.UserId,
                ServiceId = ticket.ServiceId,
                TicketStatus = ticket.TicketStatus.ToString(),
                CreatedAt = ticket.CreatedAt,
                CalledAt = ticket.CalledAt,
                CompletedAt = ticket.CompletedAt
            };
        }

        // PUT update ticket status
        // Finds the ticket by ID, updates its status, and saves
        // Returns null if the ticket doesn't exist
        public async Task<QueueTicketDto?> UpdateTicketStatusAsync(int id, UpdateQueueTicketStatusDto dto)
        {
            var ticket = await _context.QueueTickets.FindAsync(id);

            if (ticket == null)
            {
                return null;
            }

            // Convert the string status to the Status enum
            if (Enum.TryParse<Status>(dto.TicketStatus, ignoreCase: true, out var status))
            {
                ticket.TicketStatus = status;

                // Set timestamps based on the new status
                if (status == Status.Serving && ticket.CalledAt == null)
                {
                    ticket.CalledAt = DateTime.UtcNow;
                }

                if (status == Status.Completed && ticket.CompletedAt == null)
                {
                    ticket.CompletedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();

            return new QueueTicketDto
            {
                TicketId = ticket.TicketId,
                TicketNum = ticket.TicketNum,
                UserId = ticket.UserId,
                ServiceId = ticket.ServiceId,
                TicketStatus = ticket.TicketStatus.ToString(),
                CreatedAt = ticket.CreatedAt,
                CalledAt = ticket.CalledAt,
                CompletedAt = ticket.CompletedAt
            };
        }

        // DELETE ticket
        // Removes a ticket from the database by its ID
        // Returns true if deleted, false if not found
        public async Task<bool> DeleteTicketAsync(int id)
        {
            var ticket = await _context.QueueTickets.FindAsync(id);

            if (ticket == null)
            {
                return false;
            }

            _context.QueueTickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
