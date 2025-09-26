using EnvioProductos.API.Repositories;

namespace EnvioProducto.API.Models;
public class EnvioRepository : IEnvioRepository
{
    private readonly DataContext _context;
    public EnvioRepository(DataContext context)
    {
        _context = context;
    }

    public bool ActualizarEstadoEnvio(int id, string nuevoEstado)
    {
        Envio e = _context.Envios.Find(id);

        if (e == null)
            return false;

        e.Estado = nuevoEstado;
        _context.SaveChanges();
        return true;
    }

    public List<Envio> GetEnviosConFiltros(string? direccion, string? estado = null)
    {
        var query = _context.Envios.AsQueryable();

        if (!string.IsNullOrEmpty(direccion))
        {
            query = query.Where(e => e.DireccionDestino.Contains(direccion));
        }
        if (estado != null)
        {
            query = query.Where(e => e.Estado.Equals(estado));
        }
        return query.ToList();
    }

}