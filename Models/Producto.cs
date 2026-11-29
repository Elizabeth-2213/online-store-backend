using System.ComponentModel.DataAnnotations;

namespace online_store_backend.Models
{
    public class Producto
    {
        public int Id {get;set;}
        public String Nombre{get;set;} =string.Empty;   
        public String Descripcion{get;set;} =string.Empty;
        public bool Disponible{get;set;}
        public string ImagenUrl{get;set;} =string.Empty;
        public string Categoria{get;set;}
        public int? CategoriaId { get; set; }
        public Categoria? CategoriaRelacion { get; set; }

        public decimal Precio{get;set;}
 }
}