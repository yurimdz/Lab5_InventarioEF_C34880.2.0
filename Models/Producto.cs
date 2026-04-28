using System.ComponentModel.DataAnnotations;

namespace CatalogoDeProductos.Models
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Precio es requerido")]
        [Range(1, 9999999)]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "Categoría es requerida")]
        public string Categoria { get; set; }

        public bool Activo { get; set; }

        public DateTime FechaIngreso { get; set; } = DateTime.Now;
    }
}