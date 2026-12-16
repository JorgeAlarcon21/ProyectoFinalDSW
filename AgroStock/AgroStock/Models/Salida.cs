
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroStock.Models
{
    public class Salida
    {
        [Key]
        public int IdSalida { get; set; }

        [Required]
        public DateTime FechaSalida { get; set; } = DateTime.Now;

        [Required]
        [StringLength(450)]
        public string IdUsuario { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Observaciones { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCantidad { get; set; }

        // Relacion con los detalles de salida
        public ICollection<SalidaDetalle> Detalles { get; set; }
            = new List<SalidaDetalle>();
    }
}
