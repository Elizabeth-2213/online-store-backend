using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public class CategoriaPostgreSqlRepository : ICategoriaRepository
{
    private readonly PostgreSqlDbContext _context;

    public CategoriaPostgreSqlRepository(PostgreSqlDbContext context)
    {
        _context = context;
    }

    public List<Categoria> ObtenerTodas()
    {
        return _context.Categorias
            .Where(categoria => categoria.Activo)
            .ToList();
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _context.Categorias
            .FirstOrDefault(categoria => categoria.Id == id && categoria.Activo);
    }

    public Categoria Crear(Categoria categoria)
    {
        categoria.Id = 0;
        categoria.Activo = true;

        _context.Categorias.Add(categoria);
        _context.SaveChanges();

        return categoria;
    }

    public bool Actualizar(Categoria categoria)
    {
        var existente = _context.Categorias.Find(categoria.Id);

        if (existente == null || !existente.Activo)
            return false;

        existente.Nombre = categoria.Nombre;
        existente.Descripcion = categoria.Descripcion;

        _context.SaveChanges();
        return true;
    }

    public bool Desactivar(int id)
    {
        var categoria = _context.Categorias.Find(id);

        if (categoria == null || !categoria.Activo)
            return false;

        categoria.Activo = false;
        _context.SaveChanges();

        return true;
    }
}