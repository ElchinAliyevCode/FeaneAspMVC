using Microsoft.AspNetCore.Mvc;

namespace FeaneAspMVC.Controllers
{
    public class MenuController:Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
