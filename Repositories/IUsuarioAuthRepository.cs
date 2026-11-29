using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface IUsuarioAuthRepository
{
    Task<Usuario?> BuscarActivoAsync(int id, CancellationToken ct);
    Task<bool> GuardarPerfilAsync(CancellationToken ct);

    Task<Usuario?> BuscarParaLoginAsync(string correo, CancellationToken cancellationToken);
    Task<bool> RegistrarAsync(Usuario usuario, CancellationToken cancellationToken);
}
