using Microsoft.AspNetCore.Mvc;

namespace OrderManagementAPI.Controllers
{
    public class OrderItemsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
