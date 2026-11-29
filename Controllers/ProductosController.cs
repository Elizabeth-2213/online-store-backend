using Microsoft.AspNetCore.Mvc;
using online_store_backend.Models;
using online_store_backend.Services;
using Microsoft.AspNetCore.Authorization;

namespace online_store_backend.Controllers
{
    // Habilitar al registrar las dependencias de este módulo.
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _service;
        public ProductosController(IProductoService service)
        {
            _service = service; 
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult<List<Producto>> ObtenerTodos(
            [FromQuery] string? categoria,
            [FromQuery] string? busqueda)
        {
            return Ok(_service.ObtenerTodos(categoria, busqueda));
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public ActionResult<Producto> ObtenerPorId(int id)
        {
            Producto? producto = _service.ObtenerPorId(id);

            if (producto is null)
                return NotFound(new
                {
                    mensaje ="El producto no está en existencia"
                });

            return Ok(producto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult<Producto> Crear([FromBody]Producto producto)
        {
            try
            {
                 Producto nuevoProducto = _service.Crear(producto);

                return CreatedAtAction(
                    nameof(ObtenerPorId),
                    new { id = nuevoProducto.Id },
                    nuevoProducto
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public ActionResult Actualizar(
            int id,
            [FromBody] Producto producto)
        {
            try
            {
                bool actualizado = _service.Actualizar(id, producto);

                if (!actualizado)
                {
                    return NotFound(new
                    {
                        mensaje = "El producto no existe."
                    });
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // DELETE: api/productos/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public ActionResult Eliminar(int id)
        {
            bool eliminado = _service.Eliminar(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "El producto no existe."
                });
            }

            return NoContent();
        }
    }
}
