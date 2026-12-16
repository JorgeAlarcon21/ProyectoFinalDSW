
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroStock.Models
{
    public class SalidaDetalle
    {
        [Key]
        public int IdSalidaDetalle { get; set; }

        // Relacion con la cabecera
        [Required]
        public int IdSalida { get; set; }

        [ForeignKey(nameof(IdSalida))]
        public Salida Salida { get; set; } = null!;

        // Relacion con el lote
        [Required]
        public int IdLote { get; set; }

        [ForeignKey(nameof(IdLote))]
        public Lote Lote { get; set; } = null!;

        // Cantidad retirada del inventario
        [Required]
        [Column(TypeName = "decimal(12,2)")]
        [Range(typeof(decimal), "0.01", "9999999999.99",
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public decimal Cantidad { get; set; }

        // Stock antes de realizar la salida
        [Column(TypeName = "decimal(12,2)")]
        public decimal StockAnterior { get; set; }

        // Stock despues de realizar la salida
        [Column(TypeName = "decimal(12,2)")]
        public decimal StockPosterior { get; set; }
    }
}
