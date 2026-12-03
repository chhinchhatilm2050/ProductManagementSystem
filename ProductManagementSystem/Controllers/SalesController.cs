using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class SalesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
