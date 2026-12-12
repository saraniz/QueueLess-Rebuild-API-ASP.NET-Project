using System.ComponentModel.DataAnnotations;

namespace QueueLess.DTOs.QueueTicket
{
    // QueueTicketDto — Data Transfer Object for QueueTicket
    // Used to transfer QueueTicket data between the controller and the client.
    // Keeps the API contract separate from the database model (QueueTicket.cs).

    public class QueueTicketDto
    {
        public int TicketId { get; set; }

        public string TicketNum { get; set; } = string.Empty;

        public int UserId { get; set; }

        public int ServiceId { get; set; }

        public string TicketStatus { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ? means optional — can be null if the ticket hasn't been called yet
        public DateTime? CalledAt { get; set; }

        // ? means optional — can be null if the ticket hasn't been completed yet
        public DateTime? CompletedAt { get; set; }
    }

    // CreateQueueTicketDto — DTO for creating a new queue ticket
    // Contains only the fields the client needs to send when creating a ticket.
    public class CreateQueueTicketDto
    {
        [Required]
        [StringLength(20)]
        public string TicketNum { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ServiceId { get; set; }
    }

    // UpdateQueueTicketStatusDto — DTO for updating a ticket's status
    // Used by staff to change a ticket's status (Waiting, Serving, Completed, Cancelled).
    public class UpdateQueueTicketStatusDto
    {
        [Required]
        public string TicketStatus { get; set; } = string.Empty;
    }
}
