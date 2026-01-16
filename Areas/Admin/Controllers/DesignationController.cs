using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationPractice.DAL.Contexts;
using SimulationPractice.Models;

namespace SimulationPractice.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class DesignationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;


        public DesignationController(AppDbContext context, IWebHostEnvironment env = null)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Designation> designations = await _context.Designations.ToListAsync();
            return View(designations);
        }
    }
}
