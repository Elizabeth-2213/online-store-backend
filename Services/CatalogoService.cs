using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services;

public enum ResultadoCatalogo { Ok, NoExiste, Duplicado, CategoriaInvalida }

public class CatalogoService(ICatalogoRepository datos)
{
    public async Task<CategoriaDto[]> CategoriasAsync(bool todas, CancellationToken ct) =>
        (await datos.CategoriasAsync(todas, ct)).Select(DeCategoria).ToArray();

    public async Task<ProductoDto[]> ProductosAsync(
        bool todos, int? categoriaId, string? buscar, CancellationToken ct) =>
        (await datos.ProductosAsync(todos, categoriaId, buscar, ct)).Select(DeProducto).ToArray();

    public async Task<ProductoDto?> ProductoAsync(int id, bool todos, CancellationToken ct)
    {
        var producto = await datos.ProductoAsync(id, todos, ct);
        return producto is null ? null : DeProducto(producto);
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

    public async Task<(ResultadoCatalogo Resultado, ProductoDto? Item)> GuardarProductoAsync(
        int? id, ProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = id.HasValue ? await datos.ProductoAsync(id.Value, true, ct) : new Producto();
        if (producto is null) return (ResultadoCatalogo.NoExiste, null);
        var categoria = await datos.CategoriaAsync(solicitud.CategoriaId, ct);
        if (categoria is null || (!categoria.Activo && producto.CategoriaId != categoria.Id))
            return (ResultadoCatalogo.CategoriaInvalida, null);

        producto.Nombre = solicitud.Nombre.Trim();
        producto.Descripcion = solicitud.Descripcion?.Trim() ?? "";
        producto.Precio = solicitud.Precio;
        producto.Stock = solicitud.Stock;
        producto.ImagenUrl = solicitud.ImagenUrl.Trim();
        producto.CategoriaId = categoria.Id;
        producto.Categoria = categoria.Nombre;
        producto.Disponible = solicitud.Activo ?? (!id.HasValue || producto.Disponible);
        if (!id.HasValue) datos.Agregar(producto);
        await datos.GuardarAsync(ct);
        return (ResultadoCatalogo.Ok, DeProducto(producto));
    }

    public async Task<bool> DesactivarCategoriaAsync(int id, CancellationToken ct)
    {
        var categoria = await datos.CategoriaAsync(id, ct);
        if (categoria is null) return false;
        categoria.Activo = false;
        return await datos.GuardarAsync(ct);
    }

    public async Task<bool> DesactivarProductoAsync(int id, CancellationToken ct)
    {
        var producto = await datos.ProductoAsync(id, true, ct);
        if (producto is null) return false;
        producto.Disponible = false;
        return await datos.GuardarAsync(ct);
    }

    private static CategoriaDto DeCategoria(Categoria c) =>
        new(c.Id, c.Nombre, c.Descripcion, c.Activo);

    private static ProductoDto DeProducto(Producto p) =>
        new(p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock, p.CategoriaId,
            p.ImagenUrl, p.Disponible);
}
