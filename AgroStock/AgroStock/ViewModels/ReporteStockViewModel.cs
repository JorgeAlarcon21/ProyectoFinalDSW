using Microsoft.AspNetCore.Mvc.Rendering;

namespace AgroStock.ViewModels
{
    // FILA AGRUPADA DEL REPORTE
    public class ReporteStockFila
    {
        public string Grupo { get; set; } = string.Empty;
        public int CantidadLotes { get; set; }
        public decimal Stock { get; set; }

        // Porcentaje respecto del stock total filtrado
        public decimal Porcentaje { get; set; }
    }

    // REPORTE DE STOCK CON FILTROS Y PAGINACION
    public class ReporteStockViewModel
    {
        // FILTROS
        public string Agrupar { get; set; } = "producto";
        public int? IdProducto { get; set; }
        public int? IdUbicacion { get; set; }
        public string? Calidad { get; set; }
        public string? Estado { get; set; }

        // RESULTADOS DE LA PAGINA ACTUAL
        public List<ReporteStockFila> Filas { get; set; } = new();

        // TOTALES DEL CONJUNTO FILTRADO (TODAS LAS PAGINAS)
        public int TotalGrupos { get; set; }
        public int TotalLotes { get; set; }
        public decimal StockTotal { get; set; }

        // PAGINACION
        public int PaginaActual { get; set; } = 1;
        public int TamanoPagina { get; set; } = 5;

        public int TotalPaginas =>
            Math.Max(1, (int)Math.Ceiling(
                (double)TotalGrupos / TamanoPagina));

        public string TituloGrupo => Agrupar switch
        {
            "ubicacion" => "Ubicación",
            "calidad" => "Calidad",
            _ => "Producto"
        };

        // LISTAS DESPLEGABLES
        public IEnumerable<SelectListItem> Productos { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Ubicaciones { get; set; }
            = new List<SelectListItem>();
    }
}
