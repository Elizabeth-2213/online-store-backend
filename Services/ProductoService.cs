using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services;

public class ProductoService(IProductoRepository datos, ICategoriaRepository categorias) : IProductoService
{
    public async Task<ProductoDto[]> ProductosAsync(
        bool todos, int? categoriaId, string? buscar, CancellationToken ct) =>
        (await datos.ProductosAsync(todos, categoriaId, buscar, ct)).Select(DeProducto).ToArray();

    public async Task<ProductoDto?> ProductoAsync(int id, bool todos, CancellationToken ct)
    {
        var producto = await datos.ProductoAsync(id, todos, ct);
        return producto is null ? null : DeProducto(producto);
    }

    public async Task<(ResultadoCatalogo Resultado, ProductoDto? Item)> GuardarProductoAsync(
        int? id, ProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = id.HasValue ? await datos.ProductoAsync(id.Value, true, ct) : new Producto();
        if (producto is null) return (ResultadoCatalogo.NoExiste, null);
        var categoria = await categorias.CategoriaAsync(solicitud.CategoriaId, ct);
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

    public async Task<bool> DesactivarProductoAsync(int id, CancellationToken ct)
    {
        var producto = await datos.ProductoAsync(id, true, ct);
        if (producto is null) return false;
        producto.Disponible = false;
        await datos.GuardarAsync(ct);
        return true;
    }

    private static ProductoDto DeProducto(Producto p) =>
        new(p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock, p.CategoriaId,
            p.ImagenUrl, p.Disponible);
}
