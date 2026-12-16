using AgroStock.Models;
using System.ComponentModel.DataAnnotations;

namespace AgroStock.ViewModels
{
    // FILA DEVUELTA POR usp_Producto_Listar / usp_Ubicacion_Listar
    // (los nombres de columnas coinciden con las propiedades)
    public class CatalogoItemViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int CantidadLotes { get; set; }
        public decimal StockTotal { get; set; }
    }

    // LISTADO PAGINADO DE UN CATALOGO
    public class CatalogoIndexViewModel
    {
        public string? Buscar { get; set; }

        public List<CatalogoItemViewModel> Items { get; set; } = new();

        public int TotalRegistros { get; set; }
        public int PaginaActual { get; set; } = 1;
        public int TamanoPagina { get; set; } = 5;

        public int TotalPaginas =>
            Math.Max(1, (int)Math.Ceiling(
                (double)TotalRegistros / TamanoPagina));
    }

    // DETALLE Y CONFIRMACION DE ELIMINACION
    public class CatalogoDetalleViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int CantidadLotes { get; set; }
        public decimal StockTotal { get; set; }

        // Lotes asociados (para mostrar en el detalle)
        public List<Lote> Lotes { get; set; } = new();

        public bool PuedeEliminarse => CantidadLotes == 0;
    }

    // FORMULARIO DE PRODUCTO
    public class ProductoFormViewModel
    {
        public int IdProducto { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100,
            ErrorMessage = "El nombre admite como máximo 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        [StringLength(250,
            ErrorMessage = "La descripción admite como máximo 250 caracteres.")]
        public string? Descripcion { get; set; }
    }

    // FORMULARIO DE UBICACION
    public class UbicacionFormViewModel
    {
        public int IdUbicacion { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre de la ubicación es obligatorio.")]
        [StringLength(100,
            ErrorMessage = "El nombre admite como máximo 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;
    }
}
