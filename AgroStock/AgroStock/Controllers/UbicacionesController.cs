using AgroStock.Data;
using AgroStock.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace AgroStock.Controllers
{
    // Catalogo de ubicaciones: solo Administrador
    [Authorize(Roles = "Administrador")]
    public class UbicacionesController : Controller
    {
        private const int TamanoPagina = 5;

        private readonly ApplicationDbContext _context;

        public UbicacionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTADO (usp_Ubicacion_Listar) CON BUSQUEDA Y PAGINACION
        [HttpGet]
        public async Task<IActionResult> Index(
            string? buscar, int pagina = 1)
        {
            buscar = string.IsNullOrWhiteSpace(buscar)
                ? null
                : buscar.Trim();

            var items = await _context.Database
                .SqlQuery<CatalogoItemViewModel>($@"
                    EXEC dbo.usp_Ubicacion_Listar
                        @Buscar = {buscar}
                ")
                .ToListAsync();

            var model = new CatalogoIndexViewModel
            {
                Buscar = buscar,
                TotalRegistros = items.Count,
                TamanoPagina = TamanoPagina
            };

            pagina = Math.Clamp(pagina, 1, model.TotalPaginas);
            model.PaginaActual = pagina;

            // El procedimiento ya devuelve un orden determinista
            model.Items = items
                .Skip((pagina - 1) * TamanoPagina)
                .Take(TamanoPagina)
                .ToList();

            return View(model);
        }

        // DETALLE
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await ObtenerDetalle(id.Value);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Create()
        {
            return View(new UbicacionFormViewModel());
        }

        // REGISTRAR (usp_Ubicacion_Crear)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            UbicacionFormViewModel model)
        {
            Normalizar(model);

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($@"
                        EXEC dbo.usp_Ubicacion_Crear
                            @Nombre = {model.Nombre}
                    ");

                TempData["Mensaje"] =
                    $"La ubicación \"{model.Nombre}\" se registró correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                AgregarError(ex, "No se pudo registrar la ubicación.");
            }

            return View(model);
        }

        // FORMULARIO DE EDICION
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var ubicacion = await _context.Ubicaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.IdUbicacion == id);

            if (ubicacion == null)
                return NotFound();

            return View(new UbicacionFormViewModel
            {
                IdUbicacion = ubicacion.IdUbicacion,
                Nombre = ubicacion.Nombre
            });
        }

        // ACTUALIZAR (usp_Ubicacion_Editar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, UbicacionFormViewModel model)
        {
            if (id <= 0 || id != model.IdUbicacion)
                return BadRequest();

            Normalizar(model);

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($@"
                        EXEC dbo.usp_Ubicacion_Editar
                            @IdUbicacion = {model.IdUbicacion},
                            @Nombre = {model.Nombre}
                    ");

                TempData["Mensaje"] =
                    $"La ubicación \"{model.Nombre}\" se actualizó correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex) when (ex.Number == 52003)
            {
                TempData["Error"] = "La ubicación ya no existe.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                AgregarError(ex, "No se pudo actualizar la ubicación.");
            }

            return View(model);
        }

        // CONFIRMACION DE ELIMINACION
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await ObtenerDetalle(id.Value);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // ELIMINAR (usp_Ubicacion_Eliminar)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                return BadRequest();

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($@"
                        EXEC dbo.usp_Ubicacion_Eliminar
                            @IdUbicacion = {id}
                    ");

                TempData["Mensaje"] =
                    "La ubicación se eliminó correctamente.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Number switch
                {
                    52003 => "La ubicación no existe.",
                    52004 or 547 =>
                        "No se puede eliminar la ubicación porque tiene lotes asociados.",
                    _ => "No se pudo eliminar la ubicación."
                };
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // AUXILIARES
        // ==========================================

        // Quita espacios al inicio/fin y espacios repetidos,
        // y vuelve a validar el modelo con los valores limpios
        private void Normalizar(UbicacionFormViewModel model)
        {
            model.Nombre = Regex.Replace(
                model.Nombre ?? string.Empty, @"\s+", " ").Trim();

            ModelState.Remove(nameof(model.Nombre));
            TryValidateModel(model);
        }

        // Traduce los errores del procedimiento a mensajes seguros
        private void AgregarError(SqlException ex, string mensajePorDefecto)
        {
            switch (ex.Number)
            {
                case 52001:
                    ModelState.AddModelError(
                        nameof(UbicacionFormViewModel.Nombre),
                        "Ingrese el nombre de la ubicación.");
                    break;

                case 52002:
                case 2601:
                case 2627:
                    ModelState.AddModelError(
                        nameof(UbicacionFormViewModel.Nombre),
                        "Ya existe una ubicación con ese nombre.");
                    break;

                default:
                    ModelState.AddModelError(string.Empty, mensajePorDefecto);
                    break;
            }
        }

        private async Task<CatalogoDetalleViewModel?> ObtenerDetalle(int id)
        {
            var ubicacion = await _context.Ubicaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.IdUbicacion == id);

            if (ubicacion == null)
                return null;

            var lotes = await _context.Lotes
                .AsNoTracking()
                .Include(l => l.Producto)
                .Where(l => l.IdUbicacion == id)
                .OrderBy(l => l.CodigoLote)
                .ToListAsync();

            return new CatalogoDetalleViewModel
            {
                Id = ubicacion.IdUbicacion,
                Nombre = ubicacion.Nombre,
                CantidadLotes = lotes.Count,
                StockTotal = lotes.Sum(l => l.Stock),
                Lotes = lotes
            };
        }
    }
}
