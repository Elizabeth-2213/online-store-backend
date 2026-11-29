namespace online_store_backend.Models;

public enum EstadoPedido
{
    Pendiente,
    Pagado,
    Enviado,
    Entregado,
    Cancelado
}

public class Pedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int Folio { get; set; }
    public DateTimeOffset FechaUtc { get; set; }
    public string Direccion { get; set; } = string.Empty;
    public string MetodoPago { get; set; } = string.Empty;
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
    public List<DetallePedido> Detalles { get; } = [];
}
