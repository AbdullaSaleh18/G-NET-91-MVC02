using Microsoft.AspNetCore.Mvc;

namespace Assignment2_mvc.Controllers
{
    [Route("results")]
    public class ResultsController : Controller
    {
        [HttpGet("json")]
        public IActionResult Json()
        {
            return Content("Results JSON endpoint");
        }

        [HttpGet("status/{code:int}")]
        public IActionResult Status(int code)
        {
            return Content($"Status Code: {code}");
        }
    }
}