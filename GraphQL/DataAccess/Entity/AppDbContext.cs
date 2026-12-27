using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.Entity
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movie { get; set; }
        public DbSet<Hall> Hall { get; set; }
        public DbSet<Screening> Screening { get; set; }
        public DbSet<Ticket> Ticket { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Hall>().HasIndex(h => h.Name).IsUnique();
            modelBuilder.Entity<Screening>().HasIndex(s => new { s.HallId, s.StartsAt }).IsUnique();
            modelBuilder.Entity<Screening>().HasMany(s => s.Tickets).WithOne()
                .HasForeignKey(t => t.ScreeningId);
            modelBuilder.Entity<Ticket>().HasIndex(t => new { t.ScreeningId, t.Row, t.Number }).IsUnique();

            if (Database.IsNpgsql())
                modelBuilder.Entity<Screening>().Property(s => s.StartsAt).HasColumnType("timestamp without time zone");
        }
    }
}
