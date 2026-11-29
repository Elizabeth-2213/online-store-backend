using online_store_backend.Models;

namespace online_store_backend.DTOs;

public record CarritoDto(int? Id, IReadOnlyList<DetalleCarritoDto> Detalles)
{
    public long CantidadTotal => Detalles.Sum(detalle => (long)detalle.Cantidad);
    public decimal Subtotal => Detalles.Sum(detalle => detalle.Subtotal);
    public decimal CostoEnvio => ReglasEnvio.Calcular(Subtotal);
    public decimal Total => Subtotal + CostoEnvio;
}

public record DetalleCarritoDto(
    int ProductoId,
    string Nombre,
    string ImagenUrl,
    decimal PrecioUnitario,
    int Cantidad,
    bool Disponible,
    int Stock)
{
    public decimal Subtotal => PrecioUnitario * Cantidad;
}
