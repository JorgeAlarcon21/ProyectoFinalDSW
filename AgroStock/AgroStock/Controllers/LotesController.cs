
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AgroStock.Controllers
{
    [Authorize]
    public class LotesController : Controller
    {
        // Administrador y Usuario pueden consultar los lotes
        public IActionResult Index()
        {
            return View();
        }
    }
}
