
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AgroStock.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UbicacionesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
