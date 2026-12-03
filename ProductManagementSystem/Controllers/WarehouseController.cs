using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class WarehouseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
