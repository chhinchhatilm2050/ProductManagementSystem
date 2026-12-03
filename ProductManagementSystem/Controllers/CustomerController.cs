using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
