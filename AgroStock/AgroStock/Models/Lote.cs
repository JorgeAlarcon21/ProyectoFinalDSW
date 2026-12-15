
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroStock.Models
{
    public class Lote
    {
        public int IdLote { get; set; }

        [Required(ErrorMessage = "El código del lote es obligatorio.")]
        [StringLength(50)]
        public string CodigoLote { get; set; } = string.Empty;

        // Clave foránea del producto
        [Required]
        public int IdProducto { get; set; }

        public Producto Producto { get; set; } = null!;

        // Clave foránea de la ubicación
        [Required]
        public int IdUbicacion { get; set; }

        public Ubicacion Ubicacion { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? UltimaFumigacion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una calidad.")]
        [StringLength(20)]
        [RegularExpression(@"^(Codex|Europa)$",
            ErrorMessage = "La calidad debe ser Codex o Europa.")]
        public string Calidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un estado.")]
        [StringLength(2)]
        [RegularExpression(@"^(MP|PT)$",
            ErrorMessage = "El estado debe ser MP o PT.")]
        public string Estado { get; set; } = string.Empty;

        [Column(TypeName = "decimal(12,2)")]
        [Range(typeof(decimal), "0", "9999999999.99",
            ErrorMessage = "El stock no puede ser negativo.")]
        public decimal Stock { get; set; }

        [StringLength(250)]
        public string? Comentarios { get; set; }
    }
}
