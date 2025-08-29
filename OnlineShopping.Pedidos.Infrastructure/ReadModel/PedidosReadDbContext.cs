using Microsoft.EntityFrameworkCore;

namespace OnlineShopping.Pedidos.Infrastructure.ReadModel;

public class PedidosReadDbContext : DbContext
{
    public PedidosReadDbContext(DbContextOptions<PedidosReadDbContext> options) : base(options) { }

    public DbSet<PedidoReadModel> Pedidos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PedidoReadModel>().ToTable("Pedidos");
    }
}