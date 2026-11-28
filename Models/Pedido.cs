namespace online_store_backend.Models
{
    public class Pedido
    {
        public int Id{get;set;}
        public int UsuarioId{get;set;}
        public int Folio{get;set;}
        public string Direccion{get;set;}= string.Empty;
        public int Fecha{get;set;}
        public bool Pagado{get;set;}
    }
}