using Microsoft.AspNetCore.Mvc;

namespace FeaneAspMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
