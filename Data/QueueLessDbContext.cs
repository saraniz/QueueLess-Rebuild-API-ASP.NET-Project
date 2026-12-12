using Microsoft.EntityFrameworkCore; // Entity Framework Core - provides DbContext and data access APIs
using QueueLess.Models; // Application entity models mapped to database tables

namespace QueueLess.Data // Data access layer namespace containing the EF Core DbContext
{
    // DbContext represents a session with the database and manages entities, change tracking, and persistence
    public class AppDbContext : DbContext
    {
        // Constructor accepts DbContextOptions<AppDbContext> (configured connection string/provider)
        // and passes it to the base DbContext constructor to initialize the context
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet<T> represents a collection of entities of type T that can be queried and saved
        // Users table mapped to the User entity
        public DbSet<User> Users { get; set; }

        // Services table mapped to the Service entity
        public DbSet<Service> Services { get; set; }

        // QueueTickets table mapped to the QueueTicket entity
        public DbSet<QueueTicket> QueueTickets { get; set; }
    }
}