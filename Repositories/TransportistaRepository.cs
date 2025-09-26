namespace EnvioProducto.API.Models;
public class TransportistaRepository : ITransportistaRepository
{

    private readonly DataContext _context;
    public TransportistaRepository(DataContext context)
    {
        _context = context;
    }
    public string GetNombreTransportista(int id)
    {
        Transportista? t = _context.Transportistas.Find(id);
        if (t != null)
        {
            return t.Nombre;
        } else
        {
            return "No encontrado";
        }
    }
}