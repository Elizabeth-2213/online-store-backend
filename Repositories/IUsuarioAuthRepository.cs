using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface IUsuarioAuthRepository
{
    Task<Usuario?> BuscarParaLoginAsync(string correo, CancellationToken cancellationToken);
    Task<bool> RegistrarAsync(Usuario usuario, CancellationToken cancellationToken);
}
