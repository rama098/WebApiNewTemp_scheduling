using Microsoft.AspNetCore.Mvc;

namespace WebApiNewTemp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
