using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public record CategoriaSolicitud(
    [Required, StringLength(100)] string Nombre,
    [StringLength(500)] string? Descripcion,
    bool? Activa);

public record CategoriaDto(int Id, string Nombre, string Descripcion, bool Activa);
