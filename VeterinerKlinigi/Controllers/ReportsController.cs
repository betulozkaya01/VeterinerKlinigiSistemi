using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.Veterinarian)
                    .ThenInclude(v => v!.User)
                .ToListAsync();

            // Finansal ve Genel Özetler
            var completedAppointments = appointments
                .Where(a => a.Status == AppointmentStatus.Tamamlandi)
                .ToList();

            ViewBag.TotalRevenue = completedAppointments.Sum(a => a.Price);
            ViewBag.ExpectedRevenue = appointments
                .Where(a => a.Status == AppointmentStatus.Onaylandi || a.Status == AppointmentStatus.Bekliyor)
                .Sum(a => a.Price);
            ViewBag.TotalAppointments = appointments.Count;
            ViewBag.CompletedCount = completedAppointments.Count;
            ViewBag.CancelledCount = appointments.Count(a => a.Status == AppointmentStatus.IptalEdildi);

            // Grafik 1: Hizmet Bazlı Gelir Dağılımı
            var serviceStats = completedAppointments
                .GroupBy(a => a.Service?.Name ?? "Diğer")
                .Select(g => new
                {
                    ServiceName = g.Key,
                    Total = g.Sum(x => x.Price)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            ViewBag.ServiceLabels = serviceStats.Select(x => x.ServiceName).ToList();
            ViewBag.ServiceTotals = serviceStats.Select(x => x.Total).ToList();

            // Grafik 2: Veteriner Hekim Performansı (Tamamlanan Muayene Sayısı)
            var vetStats = completedAppointments
                .GroupBy(a => a.Veterinarian?.User?.FullName ?? "Belirtilmemiş")
                .Select(g => new
                {
                    VetName = "Dr. " + g.Key,
                    Count = g.Count()
                })
                .ToList();

            ViewBag.VetLabels = vetStats.Select(x => x.VetName).ToList();
            ViewBag.VetCounts = vetStats.Select(x => x.Count).ToList();

            return View();
        }
    }
}