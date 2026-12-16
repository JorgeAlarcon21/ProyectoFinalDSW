using AgroStock.Data;
using AgroStock.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace AgroStock.Controllers
{
    // Catalogo de productos: solo Administrador
    [Authorize(Roles = "Administrador")]
    public class ProductosController : Controller
    {
        private const int TamanoPagina = 5;

        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTADO (usp_Producto_Listar) CON BUSQUEDA Y PAGINACION
        [HttpGet]
        public async Task<IActionResult> Index(
            string? buscar, int pagina = 1)
        {
            buscar = string.IsNullOrWhiteSpace(buscar)
                ? null
                : buscar.Trim();

            var items = await _context.Database
                .SqlQuery<CatalogoItemViewModel>($@"
                    EXEC dbo.usp_Producto_Listar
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
            return View(new ProductoFormViewModel());
        }

        // REGISTRAR (usp_Producto_Crear)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ProductoFormViewModel model)
        {
            Normalizar(model);

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($@"
                        EXEC dbo.usp_Producto_Crear
                            @Nombre = {model.Nombre},
                            @Descripcion = {model.Descripcion}
                    ");

                TempData["Mensaje"] =
                    $"El producto \"{model.Nombre}\" se registró correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                AgregarError(ex, "No se pudo registrar el producto.");
            }

            return View(model);
        }

        // FORMULARIO DE EDICION
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
                return NotFound();

            return View(new ProductoFormViewModel
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion
            });
        }

        // ACTUALIZAR (usp_Producto_Editar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, ProductoFormViewModel model)
        {
            if (id <= 0 || id != model.IdProducto)
                return BadRequest();

            Normalizar(model);

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($@"
                        EXEC dbo.usp_Producto_Editar
                            @IdProducto = {model.IdProducto},
                            @Nombre = {model.Nombre},
                            @Descripcion = {model.Descripcion}
                    ");

                TempData["Mensaje"] =
                    $"El producto \"{model.Nombre}\" se actualizó correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex) when (ex.Number == 51003)
            {
                TempData["Error"] = "El producto ya no existe.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                AgregarError(ex, "No se pudo actualizar el producto.");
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

        // ELIMINAR (usp_Producto_Eliminar)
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
                        EXEC dbo.usp_Producto_Eliminar
                            @IdProducto = {id}
                    ");

                TempData["Mensaje"] =
                    "El producto se eliminó correctamente.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Number switch
                {
                    51003 => "El producto no existe.",
                    51004 or 547 =>
                        "No se puede eliminar el producto porque tiene lotes asociados.",
                    _ => "No se pudo eliminar el producto."
                };
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // AUXILIARES
        // ==========================================

        // Quita espacios al inicio/fin y espacios repetidos,
        // y vuelve a validar el modelo con los valores limpios
        private void Normalizar(ProductoFormViewModel model)
        {
            model.Nombre = Regex.Replace(
                model.Nombre ?? string.Empty, @"\s+", " ").Trim();

            model.Descripcion = string.IsNullOrWhiteSpace(model.Descripcion)
                ? null
                : model.Descripcion.Trim();

            ModelState.Remove(nameof(model.Nombre));
            ModelState.Remove(nameof(model.Descripcion));
            TryValidateModel(model);
        }

        // Traduce los errores del procedimiento a mensajes seguros
        private void AgregarError(SqlException ex, string mensajePorDefecto)
        {
            switch (ex.Number)
            {
                case 51001:
                    ModelState.AddModelError(
                        nameof(ProductoFormViewModel.Nombre),
                        "Ingrese el nombre del producto.");
                    break;

                case 51002:
                case 2601:
                case 2627:
                    ModelState.AddModelError(
                        nameof(ProductoFormViewModel.Nombre),
                        "Ya existe un producto con ese nombre.");
                    break;

                default:
                    ModelState.AddModelError(string.Empty, mensajePorDefecto);
                    break;
            }
        }

        private async Task<CatalogoDetalleViewModel?> ObtenerDetalle(int id)
        {
            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
                return null;

            var lotes = await _context.Lotes
                .AsNoTracking()
                .Include(l => l.Ubicacion)
                .Where(l => l.IdProducto == id)
                .OrderBy(l => l.CodigoLote)
                .ToListAsync();

            return new CatalogoDetalleViewModel
            {
                Id = producto.IdProducto,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                CantidadLotes = lotes.Count,
                StockTotal = lotes.Sum(l => l.Stock),
                Lotes = lotes
            };
        }
    }
}
