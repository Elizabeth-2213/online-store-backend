namespace online_store_backend.Models;

public class Carrito
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public List<DetalleCarrito> Detalles { get; } = [];
}
