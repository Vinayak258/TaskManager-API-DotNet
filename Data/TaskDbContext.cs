using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Models;

namespace TaskManager.Api.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed initial data if needed
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem { Id = 1, Title = "Finish API Project", Description = "Implement all CRUD endpoints", IsCompleted = false, CreatedAt = DateTime.UtcNow },
                new TaskItem { Id = 2, Title = "Write Documentation", Description = "Create README and sample requests", IsCompleted = false, CreatedAt = DateTime.UtcNow }
            );
        }
    }
}
