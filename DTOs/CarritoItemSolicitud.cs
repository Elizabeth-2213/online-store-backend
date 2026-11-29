using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public class CarritoItemSolicitud
{
    [Range(1, int.MaxValue)]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }
}