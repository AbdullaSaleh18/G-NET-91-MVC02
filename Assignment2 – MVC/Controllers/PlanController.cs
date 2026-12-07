using Assignment2_mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment2_mvc.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _context;

        public PlanController(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _context.Plans.ToListAsync();

            return View(plans);
        }

        [HttpGet]
        public IActionResult Search(int id)
        {
            return Content($"The received Plan ID is: {id}");
        }

        [HttpGet]
        public IActionResult SearchByName(string name)
        {
            return Content($"The received Plan Name is: {name}");
        }

        [HttpGet]
        public IActionResult TestForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult TestForm(string name)
        {
            return Content($"The received Name is: {name}");
        }
    }
}