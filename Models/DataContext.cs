using Microsoft.EntityFrameworkCore;

namespace EnvioProducto.API.Models;
public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options)
    : base(options) {

    }

    public DbSet<Producto> Productos { get; set; }
    public DbSet<Envio> Envios { get; set; }
    public DbSet<Transportista> Transportistas { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
}