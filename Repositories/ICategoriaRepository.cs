using online_store_backend.Models;

namespace online_store_backend.Repositories
{
    public interface ICategoriaRepository
    {
        List<Categoria> ObtenerTodas();
        Categoria? ObtenerPorId(int id);
        Categoria Crear(Categoria categoria);
        bool Actualizar(Categoria categoria);
        bool Desactivar(int id);
    }
}