using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace EnvioProducto.API.Models;
public class Producto()
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public decimal peso { get; set; }
    public int TipoProductoId { get; set; }
    public bool EsActivo { get; set; }
}