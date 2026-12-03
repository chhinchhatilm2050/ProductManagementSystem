using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class SupplierController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
