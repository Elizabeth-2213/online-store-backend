namespace online_store_backend.Models;

public class Direccion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Alias { get; set; } = string.Empty;
    public string Calle { get; set; } = string.Empty;
    public string NumeroExterior { get; set; } = string.Empty;
    public string NumeroInterior { get; set; } = string.Empty;
    public string Colonia { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Referencias { get; set; } = string.Empty;
    public bool Predeterminada { get; set; }
}
