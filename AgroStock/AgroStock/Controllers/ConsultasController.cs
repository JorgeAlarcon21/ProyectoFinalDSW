
using AgroStock.Data;
using AgroStock.Models;
using AgroStock.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgroStock.Controllers
{
    [Authorize]
    public class ConsultasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConsultasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CONSULTA TRADICIONAL MVC
        [HttpGet]
        public async Task<IActionResult> Index(
            string? codigo,
            int? idProducto,
            int? idUbicacion,
            string? calidad,
            string? estado,
            int pagina = 1)
        {
            var model = await ObtenerConsulta(
                codigo, idProducto, idUbicacion,
                calidad, estado, pagina);

            var productos = await _context.Productos
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var ubicaciones = await _context.Ubicaciones
                .AsNoTracking()
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            model.Productos = new SelectList(
                productos,
                "IdProducto",
                "Nombre",
                idProducto);

            model.Ubicaciones = new SelectList(
                ubicaciones,
                "IdUbicacion",
                "Nombre",
                idUbicacion);

            return View(model);
        }

        // CONSULTA DINAMICA MEDIANTE AJAX Y JSON
        [HttpGet]
        public async Task<IActionResult> BuscarJson(
            string? codigo,
            int? idProducto,
            int? idUbicacion,
            string? calidad,
            string? estado,
            int pagina = 1)
        {
            var model = await ObtenerConsulta(
                codigo, idProducto, idUbicacion,
                calidad, estado, pagina);

            return Json(new
            {
                totalRegistros = model.TotalRegistros,
                stockTotal = model.StockTotal,
                stockTotalFormato = model.StockTotal.ToString("N2"),
                paginaActual = model.PaginaActual,
                totalPaginas = model.TotalPaginas,

                lotes = model.Lotes.Select(l => new
                {
                    idLote = l.IdLote,
                    codigoLote = l.CodigoLote,
                    producto = l.Producto.Nombre,
                    ubicacion = l.Ubicacion.Nombre,

                    fechaIngreso =
                        l.FechaIngreso.ToString("dd/MM/yyyy"),

                    ultimaFumigacion =
                        l.UltimaFumigacion?.ToString("dd/MM/yyyy")
                        ?? "Sin registro",

                    calidad = l.Calidad,
                    estado = l.Estado,
                    stock = l.Stock,
                    stockFormato = l.Stock.ToString("N2"),

                    detalleUrl = Url.Action(
                        "Details",
                        "Lotes",
                        new { id = l.IdLote })
                }).ToList()
            });
        }

        // LOGICA COMPARTIDA DE CONSULTAS Y FILTROS
        private async Task<ConsultaLotesViewModel> ObtenerConsulta(
            string? codigo,
            int? idProducto,
            int? idUbicacion,
            string? calidad,
            string? estado,
            int pagina)
        {
            const int tamanoPagina = 3;

            IQueryable<Lote> consulta = _context.Lotes
                .AsNoTracking();

            // FILTRO POR CODIGO
            if (!string.IsNullOrWhiteSpace(codigo))
            {
                codigo = codigo.Trim();

                consulta = consulta.Where(
                    l => l.CodigoLote.Contains(codigo));
            }

            // FILTRO POR PRODUCTO
            if (idProducto.HasValue && idProducto.Value > 0)
            {
                consulta = consulta.Where(
                    l => l.IdProducto == idProducto.Value);
            }

            // FILTRO POR UBICACION
            if (idUbicacion.HasValue && idUbicacion.Value > 0)
            {
                consulta = consulta.Where(
                    l => l.IdUbicacion == idUbicacion.Value);
            }

            // FILTRO POR CALIDAD
            if (!string.IsNullOrWhiteSpace(calidad))
            {
                consulta = consulta.Where(
                    l => l.Calidad == calidad);
            }

            // FILTRO POR ESTADO
            if (!string.IsNullOrWhiteSpace(estado))
            {
                consulta = consulta.Where(
                    l => l.Estado == estado);
            }

            // TOTALES ANTES DE PAGINAR
            int totalRegistros = await consulta.CountAsync();

            decimal stockTotal = await consulta
                .SumAsync(l => (decimal?)l.Stock) ?? 0m;

            int totalPaginas = Math.Max(
                1,
                (int)Math.Ceiling(
                    (double)totalRegistros / tamanoPagina));

            pagina = Math.Clamp(pagina, 1, totalPaginas);

            // RESULTADOS PAGINADOS
            var lotes = await consulta
                .Include(l => l.Producto)
                .Include(l => l.Ubicacion)
                .OrderBy(l => l.CodigoLote)
                .ThenBy(l => l.IdLote)
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new ConsultaLotesViewModel
            {
                Codigo = codigo,
                IdProducto = idProducto,
                IdUbicacion = idUbicacion,
                Calidad = calidad,
                Estado = estado,

                Lotes = lotes,
                TotalRegistros = totalRegistros,
                StockTotal = stockTotal,

                PaginaActual = pagina,
                TamanoPagina = tamanoPagina
            };
        }
    }
}
