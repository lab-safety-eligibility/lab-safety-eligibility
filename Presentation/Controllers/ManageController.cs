using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Authorize(Roles = "Coordinator")]
public class ManageController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
