using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.VetCount = await _context.Veterinarians.CountAsync();
            ViewBag.ServiceCount = await _context.Services.CountAsync();
            ViewBag.PetCount = await _context.Pets.CountAsync();
            ViewBag.CompletedCount = await _context.Appointments
                .CountAsync(a => a.Status == AppointmentStatus.Tamamlandi);

            var featuredServices = await _context.Services
                .OrderBy(s => s.Price)
                .Take(3)
                .ToListAsync();

            return View(featuredServices);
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