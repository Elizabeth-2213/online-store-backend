using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Services;

namespace online_store_backend.Controllers
{
    [ApiController]
    [Route("api/carrito")]
    [Authorize(Roles = "Cliente", Policy = "UsuarioIdentificado")]
    public class CarritoController : ControllerBase
    {
        private readonly ICarritoService _service;

        public CarritoController(ICarritoService service)
        {
            _service = service;
        }

        private int UsuarioId =>
            int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                CultureInfo.InvariantCulture);

        [HttpGet("items")]
        public ActionResult<CarritoRespuestaDto> ObtenerCarrito()
        {
            return Ok(_service.ObtenerCarrito(UsuarioId));
        }

        [HttpPost("items")]
        public ActionResult<CarritoRespuestaDto> AgregarItem(
            CarritoItemSolicitud solicitud)
        {
            try
            {
                return Ok(_service.AgregarItem(UsuarioId, solicitud));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }

        [HttpPut("items")]
        public ActionResult<CarritoRespuestaDto> ActualizarCantidad(
            CarritoItemSolicitud solicitud)
        {
            try
            {
                var carrito = _service.ActualizarCantidad(
                    UsuarioId,
                    solicitud.ProductoId,
                    solicitud.Cantidad);

                return carrito == null
                    ? NotFound(new { mensaje = "El producto no está en el carrito." })
                    : Ok(carrito);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("items/{productoId:int}")]
        public IActionResult EliminarItem(int productoId)
        {
            return _service.EliminarItem(UsuarioId, productoId)
                ? NoContent()
                : NotFound(new { mensaje = "El producto no está en el carrito." });
        }

        [HttpDelete("items")]
        public ActionResult<CarritoRespuestaDto> VaciarItems()
        {
            return Ok(_service.VaciarItems(UsuarioId));
        }
    }
}