using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppointmentsController(
            IAppointmentService appointmentService,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _appointmentService = appointmentService;
            _context = context;
            _userManager = userManager;
        }

        private string GetCurrentUserId() => _userManager.GetUserId(User)!;
        private bool IsStaff() => User.IsInRole("Admin") || User.IsInRole("Veteriner");

        public async Task<IActionResult> Index()
        {
            if (IsStaff())
            {
                var allAppointments = await _appointmentService.GetAllAppointmentsAsync();
                return View(allAppointments);
            }

            var myAppointments = await _appointmentService.GetAppointmentsByOwnerAsync(GetCurrentUserId());
            return View(myAppointments);
        }

        [Authorize(Roles = "Uye")]
        [HttpGet]
        public async Task<IActionResult> Create(int? veterinarianId, int? serviceId, DateTime? date)
        {
            var model = new AppointmentCreateViewModel
            {
                AppointmentDate = date ?? DateTime.Today.AddDays(1)
            };

            await PopulateDropdownsAsync(model);

            if (veterinarianId.HasValue) model.VeterinarianId = veterinarianId.Value;
            if (serviceId.HasValue) model.ServiceId = serviceId.Value;

            if (model.VeterinarianId > 0 && model.ServiceId > 0)
            {
                model.AvailableSlots = await _appointmentService.GetAvailableSlotsAsync(
                    model.VeterinarianId, model.ServiceId, model.AppointmentDate);
            }

            return View(model);
        }

        [Authorize(Roles = "Uye")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentCreateViewModel model)
        {
            if (!TimeSpan.TryParse(model.SelectedTime, out TimeSpan parsedTime))
            {
                ModelState.AddModelError("SelectedTime", "Geçerli bir saat seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                if (model.VeterinarianId > 0 && model.ServiceId > 0)
                {
                    model.AvailableSlots = await _appointmentService.GetAvailableSlotsAsync(
                        model.VeterinarianId, model.ServiceId, model.AppointmentDate);
                }
                return View(model);
            }

            DateTime fullDateTime = model.AppointmentDate.Date.Add(parsedTime);
            var result = await _appointmentService.CreateAppointmentAsync(
                model.PetId, model.VeterinarianId, model.ServiceId, fullDateTime, GetCurrentUserId());

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                await PopulateDropdownsAsync(model);
                model.AvailableSlots = await _appointmentService.GetAvailableSlotsAsync(
                    model.VeterinarianId, model.ServiceId, model.AppointmentDate);
                return View(model);
            }

            TempData["SuccessMessage"] = "Randevunuz başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(int veterinarianId, int serviceId, DateTime date)
        {
            var slots = await _appointmentService.GetAvailableSlotsAsync(veterinarianId, serviceId, date);
            return Json(slots);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _appointmentService.CancelAppointmentAsync(id, GetCurrentUserId(), IsStaff());
            if (!result.Success)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Randevu iptal edildi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(AppointmentCreateViewModel model)
        {
            string userId = GetCurrentUserId();

            model.Pets = await _context.Pets
                .Where(p => p.OwnerId == userId)
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Name} ({p.Species})" })
                .ToListAsync();

            model.Veterinarians = await _context.Veterinarians
                .Include(v => v.User)
                .Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = $"{(v.User != null ? v.User.FullName : "Veteriner #" + v.Id)} — {v.Specialty} ({v.WorkStartTime:hh\\:mm}-{v.WorkEndTime:hh\\:mm})"
                })
                .ToListAsync();

            model.Services = await _context.Services
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Name} ({s.DurationMinutes} dk — {s.Price:C2})"
                })
                .ToListAsync();
        }
    }
}