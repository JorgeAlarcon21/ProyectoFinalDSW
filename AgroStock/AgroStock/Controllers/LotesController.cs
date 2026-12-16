
using AgroStock.Data;
using AgroStock.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace AgroStock.Controllers
{
    [Authorize]
    public class LotesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LotesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTADO DE LOTES
        public async Task<IActionResult> Index()
        {
            var lotes = await _context.Lotes
                .AsNoTracking()
                .Include(l => l.Producto)
                .Include(l => l.Ubicacion)
                .OrderBy(l => l.CodigoLote)
                .ToListAsync();

            return View(lotes);
        }

        // DETALLE DEL LOTE
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var lote = await _context.Lotes
                .AsNoTracking()
                .Include(l => l.Producto)
                .Include(l => l.Ubicacion)
                .FirstOrDefaultAsync(l => l.IdLote == id);

            if (lote == null)
                return NotFound();

            return View(lote);
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarListas();

            return View(new LoteFormViewModel());
        }

        // REGISTRAR LOTE MEDIANTE PROCEDIMIENTO ALMACENADO
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            LoteFormViewModel model)
        {
            if (model.Stock is decimal stock &&
                decimal.Round(stock, 2) != stock)
            {
                ModelState.AddModelError(
                    nameof(model.Stock),
                    "El stock admite hasta dos decimales.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListas(
                    model.IdProducto,
                    model.IdUbicacion);

                return View(model);
            }

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($@"
                        EXEC dbo.usp_Lote_Crear
                            @CodigoLote = {model.CodigoLote.Trim()},
                            @IdProducto = {model.IdProducto},
                            @IdUbicacion = {model.IdUbicacion},
                            @FechaIngreso = {model.FechaIngreso},
                            @UltimaFumigacion = {model.UltimaFumigacion},
                            @Calidad = {model.Calidad},
                            @Estado = {model.Estado},
                            @Stock = {model.Stock},
                            @Comentarios = {model.Comentarios}
                    ");

                TempData["Mensaje"] =
                    "El lote se registró correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                string mensaje = ex.Number switch
                {
                    50001 => "Ingrese el código del lote.",
                    50002 => "El código del lote ya existe.",
                    50003 => "El producto no existe.",
                    50004 => "La ubicación no existe.",
                    50005 => "El stock no es válido.",
                    50006 => "La calidad no es válida.",
                    50007 => "El estado no es válido.",
                    2601 or 2627 => "El código del lote ya existe.",
                    547 => "Verifique los datos y sus relaciones.",
                    _ => "No se pudo registrar el lote."
                };

                ModelState.AddModelError("", mensaje);
            }

            await CargarListas(
                model.IdProducto,
                model.IdUbicacion);

            return View(model);
        }


        // MOSTRAR FORMULARIO DE EDICION
        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var lote = await _context.Lotes
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.IdLote == id);

            if (lote == null)
                return NotFound();

            var model = new LoteFormViewModel
            {
                IdLote = lote.IdLote,
                CodigoLote = lote.CodigoLote,
                IdProducto = lote.IdProducto,
                IdUbicacion = lote.IdUbicacion,
                FechaIngreso = lote.FechaIngreso,
                UltimaFumigacion = lote.UltimaFumigacion,
                Calidad = lote.Calidad,
                Estado = lote.Estado,
                Stock = lote.Stock,
                Comentarios = lote.Comentarios
            };

            await CargarListas(
                model.IdProducto,
                model.IdUbicacion);

            return View(model);
        }

        // ACTUALIZAR LOTE MEDIANTE PROCEDIMIENTO ALMACENADO
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, LoteFormViewModel model)
        {
            if (id <= 0 || id != model.IdLote)
                return BadRequest();

            if (model.Stock is decimal stock &&
                decimal.Round(stock, 2) != stock)
            {
                ModelState.AddModelError(
                    nameof(model.Stock),
                    "El stock admite hasta dos decimales.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListas(
                    model.IdProducto,
                    model.IdUbicacion);

                return View(model);
            }

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($@"
                EXEC dbo.usp_Lote_Editar
                    @IdLote = {model.IdLote},
                    @CodigoLote = {model.CodigoLote.Trim()},
                    @IdProducto = {model.IdProducto},
                    @IdUbicacion = {model.IdUbicacion},
                    @FechaIngreso = {model.FechaIngreso},
                    @UltimaFumigacion = {model.UltimaFumigacion},
                    @Calidad = {model.Calidad},
                    @Estado = {model.Estado},
                    @Stock = {model.Stock},
                    @Comentarios = {model.Comentarios}
            ");

                TempData["Mensaje"] =
                    "El lote se actualizó correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                string mensaje = ex.Number switch
                {
                    50001 => "Ingrese el código del lote.",
                    50002 => "El código del lote ya existe.",
                    50003 => "El producto no existe.",
                    50004 => "La ubicación no existe.",
                    50005 => "El stock no es válido.",
                    50006 => "La calidad no es válida.",
                    50007 => "El estado no es válido.",
                    50008 => "El lote no existe.",
                    2601 or 2627 => "El código del lote ya existe.",
                    547 => "Verifique los datos y sus relaciones.",
                    _ => "No se pudo actualizar el lote."
                };

                ModelState.AddModelError("", mensaje);
            }

            await CargarListas(
                model.IdProducto,
                model.IdUbicacion);

            return View(model);
        }


        // MOSTRAR CONFIRMACION DE ELIMINACION
        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var lote = await _context.Lotes
                .AsNoTracking()
                .Include(l => l.Producto)
                .Include(l => l.Ubicacion)
                .FirstOrDefaultAsync(l => l.IdLote == id);

            if (lote == null)
                return NotFound();

            return View(lote);
        }

        // ELIMINAR LOTE MEDIANTE PROCEDIMIENTO ALMACENADO
        [Authorize(Roles = "Administrador")]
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
                EXEC dbo.usp_Lote_Eliminar
                    @IdLote = {id}
            ");

                TempData["Mensaje"] =
                    "El lote se eliminó correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Number switch
                {
                    50008 => "El lote no existe.",
                    547 => "No se puede eliminar el lote porque tiene registros asociados.",
                    _ => "No se pudo eliminar el lote."
                };

                return RedirectToAction(nameof(Index));
            }
        }

        // CARGAR PRODUCTOS Y UBICACIONES
        private async Task CargarListas(
            int? idProducto = null,
            int? idUbicacion = null)
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var ubicaciones = await _context.Ubicaciones
                .AsNoTracking()
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            ViewBag.Productos = new SelectList(
                productos,
                "IdProducto",
                "Nombre",
                idProducto);

            ViewBag.Ubicaciones = new SelectList(
                ubicaciones,
                "IdUbicacion",
                "Nombre",
                idUbicacion);
        }
    }
}
