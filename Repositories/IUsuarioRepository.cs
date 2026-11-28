using online_store_backend.Models;

namespace online_store_backend.Repositories
{
    public interface IUsuarioRepository
    {
        List<Usuario> ObtenerTodos();
        Usuario? ObtenerPorId(int id); 
        Usuario Crear(Usuario usuario);
        bool Actualizar(Usuario usuario);
        bool Eliminar(int id);
    }
}