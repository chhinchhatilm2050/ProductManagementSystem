using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class PurchaseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
