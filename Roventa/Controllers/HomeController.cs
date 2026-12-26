using Microsoft.AspNetCore.Mvc;
using Roventa.Models;
using System.Diagnostics;

namespace Roventa.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var context = new Roventa.Database.Models.RoventaContext();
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
