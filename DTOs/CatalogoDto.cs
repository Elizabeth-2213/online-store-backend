using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public record CategoriaSolicitud(
    [Required, StringLength(100)] string Nombre,
    [StringLength(500)] string? Descripcion,
    bool? Activa);

public record ProductoSolicitud(
    [Required, StringLength(150)] string Nombre,
    [StringLength(1000)] string? Descripcion,
    [Range(typeof(decimal), "0.01", "99999999.99")] decimal Precio,
    [Range(0, int.MaxValue)] int Stock,
    [Range(1, int.MaxValue)] int CategoriaId,
    [Required, StringLength(1000)] string ImagenUrl,
    bool? Activo);

public record CategoriaDto(int Id, string Nombre, string Descripcion, bool Activa);

public record ProductoDto(
    int Id, string Nombre, string Descripcion, decimal Precio, int Stock,
    int? CategoriaId, string ImagenUrl, bool Activo);
