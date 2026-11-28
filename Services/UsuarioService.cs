using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public List<Usuario> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public Usuario? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public Usuario Crear(Usuario usuario)
        {
            ValidarUsuario(usuario);

            usuario.Id = 0;
            usuario.Activo = true;

            return _repository.Crear(usuario);
        }

        public bool Actualizar(int id, Usuario usuario)
        {
            ValidarUsuario(usuario);

            if (_repository.ObtenerPorId(id) == null)
            {
                return false;
            }

            usuario.Id = id;

            return _repository.Actualizar(usuario);
        }

        public bool Eliminar(int id)
        {
            var usuario = _repository.ObtenerPorId(id);

            if (usuario == null)
            {
                return false;
            }

            usuario.Activo = false;

            return _repository.Actualizar(usuario);
        }

        private void ValidarUsuario(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario), "El usuario no puede ser nulo.");
            }

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
            {
                throw new ArgumentException("El nombre del usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(usuario.Correo))
            {
                throw new ArgumentException("El correo es obligatorio.");
            }
        }
    }
}