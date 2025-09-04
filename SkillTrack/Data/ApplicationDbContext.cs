using Microsoft.EntityFrameworkCore;
using SkillTrackPro.Models;


namespace SkillTrackPro.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        public DbSet<Skill> Skills { get; set; } = null!;
        public DbSet<ProgressLog> ProgressLogs { get; set; } = null!;
        public DbSet<Goal> Goals { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Skill>().Property(s => s.Level).HasMaxLength(32);
        }
    }
}