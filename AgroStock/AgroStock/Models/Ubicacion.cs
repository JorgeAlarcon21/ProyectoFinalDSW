
using System.ComponentModel.DataAnnotations;

namespace AgroStock.Models
{
    public class Ubicacion
    {
        public int IdUbicacion { get; set; }

        [Required(ErrorMessage = "El nombre de la ubicación es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        // Relacion con los lotes
        public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
    }
}
