using Microsoft.AspNetCore.Mvc;

namespace AgroStock.Controllers
{
    public class ConsultasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
