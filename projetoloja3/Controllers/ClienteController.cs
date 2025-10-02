using Microsoft.AspNetCore.Mvc;

namespace projetoloja3.Controllers
{
    public class ClienteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
