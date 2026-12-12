using System.ComponentModel.DataAnnotations;

namespace QueueLess.DTOs.Service
{
    // ServiceDto — Data Transfer Object for Service
    // Used to transfer Service data between the controller and the client.
    // Keeps the API contract separate from the database model (Service.cs).

    public class ServiceDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // CreateServiceDto — DTO for creating a new service
    // Contains only the fields the client needs to send when creating a service.
    public class CreateServiceDto
    {
        [Required]
        [StringLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }

    // UpdateServiceDto — DTO for updating an existing service
    // Contains only the fields that can be changed after creation.
    public class UpdateServiceDto
    {
        [StringLength(100)]
        public string? ServiceName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool? IsActive { get; set; }
    }
}
