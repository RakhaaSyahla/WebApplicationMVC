using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
