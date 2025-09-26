using EnvioProductos.API.DTOs;
using EnvioProductos.API.Repositories;
using EnvioProductos.API.Services;

namespace EnvioProducto.API.Models;
public class EnvioService : IEnvioService
{
    private IEnvioRepository _envioRepository;
    private ITransportistaRepository _transportistaRepository;
    public EnvioService(IEnvioRepository repository, ITransportistaRepository transportista)
    {
        _envioRepository = repository;
        _transportistaRepository = transportista;
    }
    public List<EnvioDto> GetEnviosConFiltros(string? direccion, string? estado)
    {
        List<EnvioDto> lstDto = new List<EnvioDto>();
        List<Envio> lst = _envioRepository.GetEnviosConFiltros(direccion, estado);
        lst.ForEach(e =>
        {
            string transporitstaNombre = _transportistaRepository.GetNombreTransportista(e.TransportistaId);
            EnvioDto dto = new EnvioDto();
            dto.Id = e.Id;
            dto.TransportistaNombre = transporitstaNombre;
            dto.FechaEnvio = e.FechaEnvio;
            dto.DireccionDestino = e.DireccionDestino;
            dto.CostoTotal = e.CostoTotal;
            dto.Estado = e.Estado;
            lstDto.Add(dto);
        });
        return lstDto;
    }

    public bool CancelarEnvio(int id)
    {
        return _envioRepository.ActualizarEstadoEnvio(id, "Cancelado");
    }
}