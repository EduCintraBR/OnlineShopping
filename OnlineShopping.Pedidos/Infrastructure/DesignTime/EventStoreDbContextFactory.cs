using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OnlineShopping.Pedidos.Infrastructure.DesignTime
{
    public class EventStoreDbContextFactory : IDesignTimeDbContextFactory<EventStoreDbContext>
    {
        public EventStoreDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<EventStoreDbContext>();

            // 🔹 Coloque aqui sua connection string do SQL Server
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=OnlineShopping;Trusted_Connection=True;MultipleActiveResultSets=true"
            );

            return new EventStoreDbContext(optionsBuilder.Options);
        }
    }
}
