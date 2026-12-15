
using AgroStock.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AgroStock.ViewModels
{
    public class ConsultaLotesViewModel
    {
        // FILTROS DE BUSQUEDA
        public string? Codigo { get; set; }
        public int? IdProducto { get; set; }
        public int? IdUbicacion { get; set; }
        public string? Calidad { get; set; }
        public string? Estado { get; set; }

        // RESULTADOS
        public List<Lote> Lotes { get; set; } = new();

        public int TotalRegistros { get; set; }
        public decimal StockTotal { get; set; }

        // PAGINACION
        public int PaginaActual { get; set; } = 1;
        public int TamanoPagina { get; set; } = 3;

        public int TotalPaginas =>
            Math.Max(1, (int)Math.Ceiling(
                (double)TotalRegistros / TamanoPagina));

        // LISTAS DESPLEGABLES
        public IEnumerable<SelectListItem> Productos { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Ubicaciones { get; set; }
            = new List<SelectListItem>();
    }
}
