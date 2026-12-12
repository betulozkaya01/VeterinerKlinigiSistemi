using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Veteriner")]
    public class VetPanelController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public VetPanelController(
            IAppointmentService appointmentService,
            UserManager<ApplicationUser> userManager)
        {
            _appointmentService = appointmentService;
            _userManager = userManager;
        }

        private string GetCurrentUserId() => _userManager.GetUserId(User)!;

        // Hekimin kendi randevu takvimi (İsteğe bağlı tarih filtreli)
        public async Task<IActionResult> Index(DateTime? date)
        {
            ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd");
            var appointments = await _appointmentService.GetAppointmentsByVeterinarianUserIdAsync(GetCurrentUserId(), date);
            return View(appointments);
        }

        // Muayene notu yazma ve tamamlama ekranı
        [HttpGet]
        public async Task<IActionResult> Examine(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdForVetAsync(id, GetCurrentUserId());
            if (appointment == null)
                return Forbid();

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Examine(int id, string examinationNote)
        {
            var result = await _appointmentService.CompleteAppointmentWithNoteAsync(id, GetCurrentUserId(), examinationNote);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Muayene notu kaydedildi ve randevu tamamlandı olarak işaretlendi.";
            return RedirectToAction(nameof(Index));
        }
    }
}