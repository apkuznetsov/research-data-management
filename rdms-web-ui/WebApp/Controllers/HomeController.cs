using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Webapp.Models;

namespace Webapp.Controllers
{
    public class HomeController : Controller
    {
        // Requires authentication (site-wide fallback policy); redirects to the user's experiments.
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Experiments");
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
