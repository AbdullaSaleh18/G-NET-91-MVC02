using Microsoft.AspNetCore.Mvc;

namespace Assignment2_mvc.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return Content("Products Index");
        }

        public IActionResult Details(int id)
        {
            return Content($"Product ID: {id}");
        }
    }
}