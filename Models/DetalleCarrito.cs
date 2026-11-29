namespace online_store_backend.Models;

public class DetalleCarrito
{
    public int Id { get; set; }
    public int CarritoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public int UsuarioId { get; set; }
    public Producto Producto { get; set; } = null!;
}
