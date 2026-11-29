using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public record CrearPedidoDto(
    [Range(1, int.MaxValue)] int DireccionId,
    [Required] string MetodoPago
);

public record CambiarEstadoPedidoDto(
    [Required] string Estado
);

public record DetallePedidoDto(
    int ProductoId,
    string Nombre,
    string ImagenUrl,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal
);

public record PedidoDto(
    int Id,
    string Folio,
    DateTimeOffset Fecha,
    string Direccion,
    string MetodoPago,
    string Estado,
    decimal Subtotal,
    decimal CostoEnvio,
    decimal Total,
    IReadOnlyList<DetallePedidoDto> Detalles
);
public record ProductoStockBajoDto(int Id, string Nombre, int Stock);
public record ResumenPedidosDto(
    int TotalPedidos,
    decimal TotalVendido,
    IReadOnlyDictionary<string, int> PedidosPorEstado,
    IReadOnlyList<ProductoStockBajoDto> ProductosStockBajo

);
