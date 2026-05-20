using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammeManagementSystem.Data;
using ProgrammeManagementSystem.Models;
using System.Diagnostics;

namespace ProgrammeManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // NEW: Dashboard with statistics
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.StudentCount = await _context.Students.CountAsync();
            ViewBag.LecturerCount = await _context.Lecturers.CountAsync();
            ViewBag.ModuleCount = await _context.Modules.CountAsync();
            ViewBag.RegistrationCount = await _context.Registrations.CountAsync();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}