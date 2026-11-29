using Microsoft.AspNetCore.Mvc;
using online_store_backend.Models;
using online_store_backend.Services;
using Microsoft.AspNetCore.Authorization;

namespace online_store_backend.Controllers
{
    // Habilitar al registrar las dependencias de este módulo.
    [NonController]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service; 
        public UsuariosController(IUsuarioService service)
        {
            _service = service; 
        }
        [HttpGet]
        public ActionResult<List<Usuario>> ObtenerTodos()
        {
            return Ok(_service.ObtenerTodos());
        }
        [HttpGet("{id:int}")]
        public ActionResult<Usuario> ObtenerPorId(int id)
        {
            Usuario? usuario = _service.ObtenerPorId(id);

            if(usuario is null)
            return NotFound(new
            {
                mensaje="El usuario no esta registrado"
            });
            return Ok(usuario);
        }

        [HttpPost]
        public ActionResult<Usuario> Crear([FromBody]Usuario usuario)
        {
            try
            {
                Usuario NuevoUsuario = _service.Crear(usuario);
                return CreatedAtAction(
                    nameof(ObtenerPorId),
                    new { id = NuevoUsuario.Id },
                    NuevoUsuario
                ); 
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            } 
        [HttpPut("{id:int}")]
        public ActionResult Actualizar(
            int id,
            [FromBody] Usuario usuario)
        {
            try
            {
                bool actualizado = _service.Actualizar(id, usuario);

                if (!actualizado)
                {
                    return NotFound(new
                    {
                        mensaje = "El usuario no existe."
                    });
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id:int}")] 
        public ActionResult Eliminar(int id)
        {
            bool eliminado = _service.Eliminar(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "El usuario no existe."
                });
            }

            return NoContent();
        }
    }
}
