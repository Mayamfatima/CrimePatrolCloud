using Microsoft.AspNetCore.Mvc;

namespace CrimePatrol.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}