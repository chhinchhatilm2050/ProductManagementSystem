using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
