using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
