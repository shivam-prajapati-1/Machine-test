using Event.Domain;
using Microsoft.EntityFrameworkCore;

namespace Event.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Event.Domain.Event> Events { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
    }
}