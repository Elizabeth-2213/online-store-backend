using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public record CantidadCarritoDto([Range(1, int.MaxValue)] int Cantidad);
