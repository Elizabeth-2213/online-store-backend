using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public record AgregarCarritoDto(
    [Range(1, int.MaxValue)] int ProductoId,
    [Range(1, int.MaxValue)] int Cantidad);
