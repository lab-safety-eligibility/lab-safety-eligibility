using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

public class EligibilityController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
