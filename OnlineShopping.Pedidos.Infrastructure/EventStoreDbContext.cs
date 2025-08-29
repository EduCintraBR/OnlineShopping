using Microsoft.EntityFrameworkCore;
using OnlineShopping.Pedidos.Domain.Aggregates;

namespace OnlineShopping.Pedidos.Infrastructure
{
    public class EventStoreDbContext : DbContext
    {
        public EventStoreDbContext(DbContextOptions<EventStoreDbContext> options)
            : base(options)
        {
        }

        public DbSet<StoredEvent> StoredEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StoredEvent>(entity =>
            {
                entity.ToTable("StoredEvents");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.AggregateId)
                    .IsRequired();

                entity.Property(e => e.EventType)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.Data)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
