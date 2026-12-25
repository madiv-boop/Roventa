using Microsoft.AspNetCore.Mvc;
using Roventa.Database.Models;
using Roventa.Models;
using System.Diagnostics;

namespace Roventa.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var context = new RoventaContext();
            var services = context.Services.ToList();
            return View(services);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
