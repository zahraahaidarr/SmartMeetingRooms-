using MeetingRooms.Models;
using Microsoft.EntityFrameworkCore; 

namespace MeetingRooms.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } 
    }
}
