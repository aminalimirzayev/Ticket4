using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace SimulationPractice.Controllers
{
    public class HomeController : Controller
    {
        

        public IActionResult Index()
        {
            return View();
        }
    }
}
