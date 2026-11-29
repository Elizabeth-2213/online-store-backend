using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public List<Categoria> ObtenerTodas()
        {
            return _repository.ObtenerTodas();
        }

        public Categoria? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public Categoria Crear(Categoria categoria)
        {
            ValidarCategoria(categoria);

            categoria.Id = 0;
            categoria.Activo = true;

            return _repository.Crear(categoria);
        }

        public bool Actualizar(int id, Categoria categoria)
        {
            ValidarCategoria(categoria);

            if (_repository.ObtenerPorId(id) == null)
                return false;

            categoria.Id = id;
            categoria.Activo = true;

            return _repository.Actualizar(categoria);
        }

        public bool Desactivar(int id)
        {
            return _repository.Desactivar(id);
        }

        private static void ValidarCategoria(Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentNullException(nameof(categoria));

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");

            categoria.Nombre = categoria.Nombre.Trim();
            categoria.Descripcion = categoria.Descripcion?.Trim() ?? string.Empty;
        }
    }
}