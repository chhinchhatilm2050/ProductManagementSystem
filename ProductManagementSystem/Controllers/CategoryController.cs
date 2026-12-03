using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
