using QueueLess.Data;
using QueueLess.DTOs.Service;
using QueueLess.Models;
using Microsoft.EntityFrameworkCore;

namespace QueueLess.Services
{
    // ServiceService — Implements IServiceService with actual business logic
    // Uses AppDbContext to query and save Service entities to the database.
    // Follows the same dependency injection pattern as AuthUser.

    public class ServiceService : IServiceService
    {
        private readonly AppDbContext _context; // EF Core database context — used to query and save services

        // Dependency injection constructor — receives AppDbContext from the DI container
        public ServiceService(AppDbContext context)
        {
            _context = context;
        }

        // GET all services
        // Retrieves all Service records from the database and maps them to ServiceDto
        public async Task<List<ServiceDto>> GetAllServicesAsync()
        {
            return await _context.Services
                .Select(s => new ServiceDto
                {
                    Id = s.Id,
                    ServiceName = s.ServiceName,
                    Description = s.Description,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();
        }

        // GET service by ID
        // Finds a single service by its primary key; returns null if not found
        public async Task<ServiceDto?> GetServiceByIdAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return null;
            }

            return new ServiceDto
            {
                Id = service.Id,
                ServiceName = service.ServiceName,
                Description = service.Description,
                IsActive = service.IsActive,
                CreatedAt = service.CreatedAt
            };
        }

        // POST create service
        // Maps CreateServiceDto to a Service entity, saves it, and returns the created ServiceDto
        public async Task<ServiceDto> CreateServiceAsync(CreateServiceDto dto)
        {
            var service = new Service
            {
                ServiceName = dto.ServiceName,
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return new ServiceDto
            {
                Id = service.Id,
                ServiceName = service.ServiceName,
                Description = service.Description,
                IsActive = service.IsActive,
                CreatedAt = service.CreatedAt
            };
        }

        // PUT update service
        // Finds the service by ID, updates its fields from UpdateServiceDto, and saves
        // Returns null if the service doesn't exist
        public async Task<ServiceDto?> UpdateServiceAsync(int id, UpdateServiceDto dto)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return null;
            }

            // Only update fields that were provided (not null)
            if (dto.ServiceName != null)
            {
                service.ServiceName = dto.ServiceName;
            }

            if (dto.Description != null)
            {
                service.Description = dto.Description;
            }

            if (dto.IsActive.HasValue)
            {
                service.IsActive = dto.IsActive.Value;
            }

            await _context.SaveChangesAsync();

            return new ServiceDto
            {
                Id = service.Id,
                ServiceName = service.ServiceName,
                Description = service.Description,
                IsActive = service.IsActive,
                CreatedAt = service.CreatedAt
            };
        }

        // DELETE service
        // Removes a service from the database by its ID
        // Returns true if deleted, false if not found
        public async Task<bool> DeleteServiceAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return false;
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
