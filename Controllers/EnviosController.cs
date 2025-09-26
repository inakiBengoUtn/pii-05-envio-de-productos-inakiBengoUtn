using Microsoft.AspNetCore.Mvc;
using EnvioProductos.API.Services;
using EnvioProductos.API.DTOs;

namespace EnvioProductos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnviosController : ControllerBase
    {
        // TODO: Los estudiantes deben inyectar el servicio aquí
        private readonly IEnvioService _envioService;

        // TODO: Los estudiantes deben implementar el constructor
        public EnviosController(IEnvioService envioService)
        {
            _envioService = envioService;
        }

        /// <summary>
        /// GET /envios: Consultar todos los envíos con filtros opcionales por dirección y/o estado
        /// </summary>
        /// <param name="direccion">Filtro por dirección (búsqueda por patrón)</param>
        /// <param name="estado">Filtro por estado</param>
        /// <returns>Lista de envíos que coinciden con los filtros</returns>
        [HttpGet]
        public ActionResult<IEnumerable<EnvioDto>> GetEnvios([FromQuery] string? direccion = null, [FromQuery] string? estado = null)
        {
            // TODO: Implementar filtros por dirección y estado
            // Ejemplo de implementación:
            var envios = _envioService.GetEnviosConFiltros(direccion, estado);
            // return Ok(envios);
            
            return Ok(envios);
        }

        /// <summary>
        /// DELETE /envios/:id: Registrar la cancelación de un envío
        /// </summary>
        /// <param name="id">ID del envío a cancelar</param>
        /// <returns>Resultado de la operación</returns>
        [HttpDelete("{id}")]
        public ActionResult CancelarEnvio(int id)
        {
            // TODO: Implementar cancelación
            // Validar que el estado no sea "Cancelado"
            // Actualizar estado a "Cancelado"
            // Ejemplo:
            var resultado = _envioService.CancelarEnvio(id);
            if (!resultado)
                return BadRequest("No se pudo llevar a cabo la accion.");
            return Ok("La accion se realizo correctamente");
        }
    }
}