using Microsoft.EntityFrameworkCore;

namespace OnlineShopping.Pedidos.Infrastructure
{
    public class EventStoreDbContext : DbContext
    {
        public DbSet<EventRecord> Events => Set<EventRecord>();

        public EventStoreDbContext(DbContextOptions<EventStoreDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EventRecord>(entity =>
            {
                entity.ToTable("Events");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Type)
                    .HasMaxLength(100);
            });
        }
    }
}
