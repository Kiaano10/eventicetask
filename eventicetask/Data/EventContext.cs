using eventicetask.Models;
using Microsoft.EntityFrameworkCore;

namespace eventicetask.Data
{
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;

    public class EventContext : IdentityDbContext
    {
        public EventContext(DbContextOptions<EventContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);   // IMPORTANT — keep this first

            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    Id = 1,
                    Name = "Zama party",
                    capacity = 150,
                    Description = "tops"
                }
            );
        }

        public DbSet<Event> Events { get; set; }
    }
}
