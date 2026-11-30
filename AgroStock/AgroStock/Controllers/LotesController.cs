using Microsoft.AspNetCore.Mvc;

namespace AgroStock.Controllers
{
    public class LotesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
