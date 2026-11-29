namespace online_store_backend.Models
{
    public class Producto
    {
        public int Id {get;set;}
        public string Nombre{get;set;} =string.Empty;
        public string Descripcion{get;set;} =string.Empty;
        public bool Disponible{get;set;}
        public int Stock { get; set; }
        public string ImagenUrl{get;set;} =string.Empty;

        public string Categoria{get;set;} =string.Empty;
        public int? CategoriaId { get; set; }
        public Categoria? CategoriaRelacion { get; set; }

        public decimal Precio{get;set;}
 }
}