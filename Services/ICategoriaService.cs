using online_store_backend.Models;

namespace online_store_backend.Services
{
    public interface ICategoriaService
    {
        List<Categoria> ObtenerTodas();
        Categoria? ObtenerPorId(int id);
        Categoria Crear(Categoria categoria);
        bool Actualizar(int id, Categoria categoria);
        bool Desactivar(int id);
    }
}