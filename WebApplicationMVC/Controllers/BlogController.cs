using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
    public class BlogController : Controller
    {
        [Route("my-Blog")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
