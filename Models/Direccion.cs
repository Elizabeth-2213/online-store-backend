namespace online_store_backend.Models
{
    public class Direccion
    {
        public int Id{get;set;}
        public string Calle{get;set;} = string.Empty;
        public string Colonia{get;set;} = string.Empty;
        public int UsuarioId{get;set;}
        
    }
}