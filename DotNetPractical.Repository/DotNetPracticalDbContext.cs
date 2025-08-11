using DotNetPractical.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace DotNetPractical.Repository
{
    public class DotNetPracticalDbContext : DbContext
    {
        public DotNetPracticalDbContext(DbContextOptions<DotNetPracticalDbContext> options)
       : base(options)
        { }

        public DbSet<WorkTask> WorkTasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
