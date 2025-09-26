using Microsoft.EntityFrameworkCore.Query;

namespace EnvioProducto.API.Models;
public class DetalleEnvio()
{
    public int Id { get; set; }
    public int EnvioId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}
