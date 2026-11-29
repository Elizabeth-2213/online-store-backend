using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services;

public class CategoriaService(ICategoriaRepository datos) : ICategoriaService
{
    public async Task<CategoriaDto[]> CategoriasAsync(bool todas, CancellationToken ct) =>
        (await datos.CategoriasAsync(todas, ct)).Select(DeCategoria).ToArray();

    public async Task<CategoriaDto?> ObtenerActivaAsync(int id, CancellationToken ct)
    {
        var categoria = await datos.CategoriaAsync(id, ct);
        return categoria is { Activo: true } ? DeCategoria(categoria) : null;
    }

    public async Task<(ResultadoCatalogo Resultado, CategoriaDto? Item)> GuardarCategoriaAsync(
        int? id, CategoriaSolicitud solicitud, CancellationToken ct)
    {
        var categoria = id.HasValue ? await datos.CategoriaAsync(id.Value, ct) : new Categoria();
        if (categoria is null) return (ResultadoCatalogo.NoExiste, null);

        categoria.Nombre = solicitud.Nombre.Trim();
        categoria.Descripcion = solicitud.Descripcion?.Trim() ?? "";
        categoria.Activo = solicitud.Activa ?? (!id.HasValue || categoria.Activo);
        if (!id.HasValue) datos.Agregar(categoria);
        return await datos.GuardarAsync(ct)
            ? (ResultadoCatalogo.Ok, DeCategoria(categoria))
            : (ResultadoCatalogo.Duplicado, null);
    }

    public async Task<bool> DesactivarCategoriaAsync(int id, CancellationToken ct)
    {
        var categoria = await datos.CategoriaAsync(id, ct);
        if (categoria is null) return false;
        categoria.Activo = false;
        return await datos.GuardarAsync(ct);
    }

    private static CategoriaDto DeCategoria(Categoria c) =>
        new(c.Id, c.Nombre, c.Descripcion, c.Activo);

}
