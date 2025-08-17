using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Models;
//using TaskTracker.API.Models;

namespace TaskTracker.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
