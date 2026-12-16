using AgroStock.Data;
using AgroStock.Models;
using AgroStock.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgroStock.Controllers
{
    // Reportes: cualquier usuario autenticado (Administrador o Usuario)
    [Authorize]
    public class ReportesController : Controller
    {
        private const int TamanoPagina = 5;

        private static readonly string[] Agrupaciones =
            { "producto", "ubicacion", "calidad" };

        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // REPORTE DE STOCK AGRUPADO CON FILTROS Y PAGINACION
        [HttpGet]
        public async Task<IActionResult> Index(
            string? agrupar,
            int? idProducto,
            int? idUbicacion,
            string? calidad,
            string? estado,
            int pagina = 1)
        {
            // VALIDAR PARAMETROS
            agrupar = Agrupaciones.Contains(agrupar)
                ? agrupar!
                : "producto";

            if (calidad is not ("Codex" or "Europa"))
                calidad = null;

            if (estado is not ("MP" or "PT"))
                estado = null;

            if (idProducto <= 0) idProducto = null;
            if (idUbicacion <= 0) idUbicacion = null;

            // 1. APLICAR FILTROS ANTES DE AGRUPAR
            IQueryable<Lote> consulta = _context.Lotes.AsNoTracking();

            if (idProducto.HasValue)
                consulta = consulta.Where(l => l.IdProducto == idProducto.Value);

            if (idUbicacion.HasValue)
                consulta = consulta.Where(l => l.IdUbicacion == idUbicacion.Value);

            if (calidad != null)
                consulta = consulta.Where(l => l.Calidad == calidad);

            if (estado != null)
                consulta = consulta.Where(l => l.Estado == estado);

            // 2. TOTALES DE TODO EL CONJUNTO FILTRADO
            int totalLotes = await consulta.CountAsync();

            decimal stockTotal = await consulta
                .SumAsync(l => (decimal?)l.Stock) ?? 0m;

            // 3. AGRUPAR Y SUMAR STOCK
            IQueryable<ReporteStockFila> grupos = agrupar switch
            {
                "ubicacion" => consulta
                    .GroupBy(l => l.Ubicacion.Nombre)
                    .Select(g => new ReporteStockFila
                    {
                        Grupo = g.Key,
                        CantidadLotes = g.Count(),
                        Stock = g.Sum(l => l.Stock)
                    }),

                "calidad" => consulta
                    .GroupBy(l => l.Calidad)
                    .Select(g => new ReporteStockFila
                    {
                        Grupo = g.Key,
                        CantidadLotes = g.Count(),
                        Stock = g.Sum(l => l.Stock)
                    }),

                _ => consulta
                    .GroupBy(l => l.Producto.Nombre)
                    .Select(g => new ReporteStockFila
                    {
                        Grupo = g.Key,
                        CantidadLotes = g.Count(),
                        Stock = g.Sum(l => l.Stock)
                    })
            };

            int totalGrupos = await grupos.CountAsync();

            var model = new ReporteStockViewModel
            {
                Agrupar = agrupar,
                IdProducto = idProducto,
                IdUbicacion = idUbicacion,
                Calidad = calidad,
                Estado = estado,
                TotalGrupos = totalGrupos,
                TotalLotes = totalLotes,
                StockTotal = stockTotal,
                TamanoPagina = TamanoPagina
            };

            // 4. PAGINAR CON ORDEN DETERMINISTA
            pagina = Math.Clamp(pagina, 1, model.TotalPaginas);
            model.PaginaActual = pagina;

            model.Filas = await grupos
                .OrderByDescending(f => f.Stock)
                .ThenBy(f => f.Grupo)
                .Skip((pagina - 1) * TamanoPagina)
                .Take(TamanoPagina)
                .ToListAsync();

            foreach (var fila in model.Filas)
            {
                fila.Porcentaje = stockTotal == 0
                    ? 0
                    : Math.Round(fila.Stock * 100 / stockTotal, 2);
            }

            // 5. LISTAS DESPLEGABLES
            model.Productos = new SelectList(
                await _context.Productos.AsNoTracking()
                    .OrderBy(p => p.Nombre).ToListAsync(),
                "IdProducto", "Nombre", idProducto);

            model.Ubicaciones = new SelectList(
                await _context.Ubicaciones.AsNoTracking()
                    .OrderBy(u => u.Nombre).ToListAsync(),
                "IdUbicacion", "Nombre", idUbicacion);

            return View(model);
        }
    }
}
