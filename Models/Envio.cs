namespace EnvioProducto.API.Models;
public class Envio()
{
    public int Id { get; set; }
    public DateTime FechaEnvio { get; set; }
    public string DireccionDestino { get; set; }
    public string Estado {  get; set; }
    public int TransportistaId { get; set;}
    public decimal CostoTotal { get; set; }
    public bool EsActivo { get; set; }
}