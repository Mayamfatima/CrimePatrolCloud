using CrimePatrol.Web.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace CrimePatrol.Web.Controllers
{
    public class DashboardController
        : Controller
    {
        public IActionResult Citizen()
        {
            return View();
        }

        [RoleAuthorize("Officer")]
        public IActionResult Officer()
        {
            return View();
        }

        [RoleAuthorize("Admin")]
        public IActionResult Admin()
        {
            return View();
        }
    }
}