
using AgroStock.Data;
using AgroStock.Services;
using AgroStock.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroStock.Controllers
{
    [Authorize(Roles = "Administrador,Usuario")]
    public class SalidasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly SalidaService _salidaService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<SalidasController> _logger;

        public SalidasController(
            ApplicationDbContext context,
            SalidaService salidaService,
            UserManager<ApplicationUser> userManager,
            ILogger<SalidasController> logger)
        {
            _context = context;
            _salidaService = salidaService;
            _userManager = userManager;
            _logger = logger;
        }

        // ==========================================
        // LISTADO DE SALIDAS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var salidas = await _context.Salidas
                .AsNoTracking()
                .Include(s => s.Detalles)
                .OrderByDescending(s => s.FechaSalida)
                .ThenByDescending(s => s.IdSalida)
                .ToListAsync();

            return View(salidas);
        }

        // ==========================================
        // DETALLE DE UNA SALIDA
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var salida = await _context.Salidas
                .AsNoTracking()
                .Include(s => s.Detalles)
                    .ThenInclude(d => d.Lote)
                        .ThenInclude(l => l.Producto)
                .Include(s => s.Detalles)
                    .ThenInclude(d => d.Lote)
                        .ThenInclude(l => l.Ubicacion)
                .FirstOrDefaultAsync(s => s.IdSalida == id);

            if (salida == null)
            {
                return NotFound();
            }

            return View(salida);
        }

        // ==========================================
        // FORMULARIO DEL CARRITO DE SALIDA
        // ==========================================

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            var lotes = await _context.Lotes
                .AsNoTracking()
                .Include(l => l.Producto)
                .Include(l => l.Ubicacion)
                .Where(l => l.Stock > 0)
                .OrderBy(l => l.CodigoLote)
                .ToListAsync();

            return View(lotes);
        }

        // ==========================================
        // REGISTRAR SALIDA MEDIANTE AJAX Y JSON
        // ==========================================

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            [FromBody] SalidaViewModel? model)
        {
            if (model == null || !ModelState.IsValid)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = "Los datos de la salida no son válidos."
                });
            }

            if (model.Items == null ||
                model.Items.Count == 0 ||
                model.Items.Any(i => i == null))
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = "Debe seleccionar al menos un lote válido."
                });
            }

            // Obtener el usuario autenticado

            string? idUsuario =
                _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(idUsuario))
            {
                return Unauthorized(new
                {
                    exito = false,
                    mensaje = "No se identificó al usuario."
                });
            }

            try
            {
                // Convertir los datos del carrito

                var items = model.Items
                    .Select(i => new ItemSalida(
                        i.IdLote,
                        i.Cantidad))
                    .ToList();

                // Ejecutar el proceso transaccional

                int idSalida =
                    await _salidaService.RegistrarSalidaAsync(
                        idUsuario,
                        model.Observaciones,
                        items);

                return Json(new
                {
                    exito = true,
                    mensaje = "La salida se registró correctamente.",
                    idSalida = idSalida,
                    detalleUrl = Url.Action(
                        "Details",
                        new { id = idSalida })
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se pudo registrar la salida.");

                return BadRequest(new
                {
                    exito = false,
                    mensaje = "No se pudo registrar la salida. " +
                              "Verifique los lotes, las cantidades " +
                              "y el stock disponible."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al registrar la salida de inventario.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al registrar la salida."
                });
            }
        }
    }
}
