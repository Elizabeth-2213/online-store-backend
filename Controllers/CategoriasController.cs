using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.Models;
using online_store_backend.Services;

namespace online_store_backend.Controllers
{
    [ApiController]
    [Route("api/categorias")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult<List<Categoria>> ObtenerTodas()
        {
            return Ok(_service.ObtenerTodas());
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public ActionResult<Categoria> ObtenerPorId(int id)
        {
            var categoria = _service.ObtenerPorId(id);

            if (categoria == null)
                return NotFound(new { mensaje = "La categoría no existe." });

            return Ok(categoria);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult<Categoria> Crear(Categoria categoria)
        {
            try
            {
                var creada = _service.Crear(categoria);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Actualizar(int id, Categoria categoria)
        {
            try
            {
                if (!_service.Actualizar(id, categoria))
                    return NotFound(new { mensaje = "La categoría no existe." });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Desactivar(int id)
        {
            if (!_service.Desactivar(id))
                return NotFound(new { mensaje = "La categoría no existe." });

            return NoContent();
        }
    }
}