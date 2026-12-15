
using System.ComponentModel.DataAnnotations;

namespace AgroStock.Models
{
    public class Producto
    {
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        // Relacion con los lotes
        public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
    }
}
