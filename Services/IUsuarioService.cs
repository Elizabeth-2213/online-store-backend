using online_store_backend.Models;

namespace online_store_backend.Services
{
    public interface IUsuarioService
    {
        List<Usuario> ObtenerTodos(); 
        Usuario? ObtenerPorId(int id);
        Usuario Crear(Usuario usuario); 
        bool Actualizar(int id, Usuario usuario);
        bool Eliminar(int id);
    }
}