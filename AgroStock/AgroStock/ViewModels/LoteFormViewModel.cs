
using System.ComponentModel.DataAnnotations;

namespace AgroStock.ViewModels
{
    public class LoteFormViewModel
    {
        public int IdLote { get; set; }

        [Required(ErrorMessage = "Ingrese el código del lote.")]
        [StringLength(50)]
        [Display(Name = "Código del lote")]
        public string CodigoLote { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un producto.")]
        [Display(Name = "Producto")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione una ubicación.")]
        [Display(Name = "Ubicación")]
        public int IdUbicacion { get; set; }

        [Required(ErrorMessage = "Ingrese la fecha de ingreso.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de ingreso")]
        public DateTime? FechaIngreso { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Última fumigación")]
        public DateTime? UltimaFumigacion { get; set; }

        [Required(ErrorMessage = "Seleccione la calidad.")]
        [RegularExpression(@"^(Codex|Europa)$",
            ErrorMessage = "Calidad no válida.")]
        public string Calidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione el estado.")]
        [RegularExpression(@"^(MP|PT)$",
            ErrorMessage = "Estado no válido.")]
        public string Estado { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el stock.")]
        [Range(typeof(decimal), "0", "9999999999.99",
            ErrorMessage = "Ingrese un stock válido y no negativo.")]
        [Display(Name = "Stock (kg)")]
        public decimal? Stock { get; set; }

        [StringLength(250)]
        public string? Comentarios { get; set; }
    }
}
