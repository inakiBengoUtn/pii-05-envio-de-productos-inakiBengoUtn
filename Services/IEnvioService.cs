using EnvioProducto.API.Models;
using EnvioProductos.API.DTOs;

namespace EnvioProductos.API.Services
{
    /// <summary>
    /// Interfaz para el servicio de Envios
    /// Los estudiantes deben implementar esta interfaz
    /// </summary>
    public interface IEnvioService
    {
        /// <summary>
        /// Obtener env�os con filtros opcionales
        /// </summary>
        /// <param name="direccion">Filtro por direcci�n (b�squeda por patr�n)</param>
        /// <param name="estado">Filtro por estado</param>
        /// <returns>Lista de env�os en formato DTO</returns>
        // TODO: Implementar m�todo
        List<EnvioDto> GetEnviosConFiltros(string? direccion, string? estado);

        /// <summary>
        /// Cancelar un env�o (actualizar estado a "Cancelado")
        /// </summary>
        /// <param name="id">ID del env�o a cancelar</param>
        /// <returns>Resultado de la operaci�n</returns>
        // TODO: Implementar m�todo
        bool CancelarEnvio(int id);
    }

}