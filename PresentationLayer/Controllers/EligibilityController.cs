using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers;

public class EligibilityController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
