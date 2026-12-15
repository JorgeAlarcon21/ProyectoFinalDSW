
using System.ComponentModel.DataAnnotations;

namespace AgroStock.ViewModels
{
    public class SalidaViewModel
    {
        [StringLength(250,
            ErrorMessage = "Las observaciones no pueden superar 250 caracteres.")]
        public string? Observaciones { get; set; }

        [Required]
        [MinLength(1,
            ErrorMessage = "Debe seleccionar al menos un lote.")]
        public List<SalidaItemViewModel> Items { get; set; }
            = new();
    }

    public class SalidaItemViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un lote válido.")]
        public int IdLote { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999.99",
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public decimal Cantidad { get; set; }
    }
}
