using Microsoft.AspNetCore.Mvc;

namespace AgroStock.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
