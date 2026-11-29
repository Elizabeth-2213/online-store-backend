namespace online_store_backend.DTOs;

public class CarritoItemRespuestaDto
{
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Importe { get; set; }
}
public class CarritoRespuestaDto
{
    public List<CarritoItemRespuestaDto> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Envio { get; set; }
    public decimal Total { get; set; }
}

