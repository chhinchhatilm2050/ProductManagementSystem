using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
