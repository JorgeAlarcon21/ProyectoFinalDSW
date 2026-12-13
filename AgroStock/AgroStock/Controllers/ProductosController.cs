
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AgroStock.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
