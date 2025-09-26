using EnvioProducto.API.Models;

namespace EnvioProductos.API.Repositories
{
    /// <summary>
    /// Interfaz para el repositorio de Envios
    /// Los estudiantes deben implementar esta interfaz
    /// </summary>
    public interface IEnvioRepository
    {
        /// <summary>
        /// Consultar env�os por direcci�n de cliente y estado
        /// </summary>
        /// <param name="direccion">Filtro por direcci�n (b�squeda por patr�n)</param>
        /// <param name="estado">Filtro por estado</param>
        /// <returns>Lista de env�os que coinciden con los filtros</returns>
        // TODO: Implementar m�tod
        List<Envio> GetEnviosConFiltros(string? direccion, string? estado);

        /// <summary>
        /// Obtener un env�o por ID
        /// </summary>
        /// <param name="id">ID del env�o</param>
        /// <returns>Env�o encontrado o null</returns>
        // TODO: Implementar  m�todo

        /// <summary>
        /// Actualizar el estado de un env�o
        /// </summary>
        /// <param name="id">ID del env�o</param>
        /// <param name="nuevoEstado">Nuevo estado</param>
        /// <returns>true si se actualiz� correctamente</returns>
        // TODO: Implementar m�todo
        bool ActualizarEstadoEnvio(int id, string nuevoEstado);

    }
}