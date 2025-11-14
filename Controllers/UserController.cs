using Microsoft.AspNetCore.Mvc;

namespace reserva.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
