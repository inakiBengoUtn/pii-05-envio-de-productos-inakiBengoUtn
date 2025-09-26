namespace EnvioProducto.API.Models;
public class Transportista()
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public bool EsActivo { get; set; }
}