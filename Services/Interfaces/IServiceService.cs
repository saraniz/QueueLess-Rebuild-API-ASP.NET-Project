using QueueLess.DTOs.Service;
using QueueLess.Models;

namespace QueueLess.Services
{
    // IServiceService — Interface contract for service operations
    // Defines what the ServiceService must do without specifying how.
    // Following the same pattern as IAuthService: loose coupling and testability.

    public interface IServiceService
    {
        // Get all services from the database
        Task<List<ServiceDto>> GetAllServicesAsync();

        // Get a single service by its ID
        // Returns null if the service doesn't exist
        Task<ServiceDto?> GetServiceByIdAsync(int id);

        // Create a new service
        // Takes a CreateServiceDto with the input data
        Task<ServiceDto> CreateServiceAsync(CreateServiceDto dto);

        // Update an existing service
        // Returns null if the service doesn't exist
        Task<ServiceDto?> UpdateServiceAsync(int id, UpdateServiceDto dto);

        // Delete a service by its ID
        // Returns true if deleted, false if not found
        Task<bool> DeleteServiceAsync(int id);
    }
}
