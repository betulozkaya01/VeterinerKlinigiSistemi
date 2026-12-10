using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize]
    public class VaccinationsController : Controller
    {
        private readonly IVaccinationService _vaccinationService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VaccinationsController(
            IVaccinationService vaccinationService,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _vaccinationService = vaccinationService;
            _context = context;
            _userManager = userManager;
        }

        private string GetCurrentUserId() => _userManager.GetUserId(User)!;
        private bool IsStaff() => User.IsInRole("Admin") || User.IsInRole("Veteriner");

        // Belirli bir evcil hayvanın aşı karnesini listeler (/Vaccinations/Index?petId=1)
        public async Task<IActionResult> Index(int petId)
        {
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == petId);
            if (pet == null)
                return NotFound();

            // Üye ise ve hayvan kendisine ait değilse erişimi reddet (IDOR koruması)
            if (!IsStaff() && pet.OwnerId != GetCurrentUserId())
                return Forbid();

            ViewBag.Pet = pet;
            var records = await _vaccinationService.GetVaccinationsByPetIdAsync(petId, IsStaff() ? null : GetCurrentUserId());
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int petId)
        {
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == petId);
            if (pet == null)
                return NotFound();

            if (!IsStaff() && pet.OwnerId != GetCurrentUserId())
                return Forbid();

            ViewBag.PetName = pet.Name;
            var model = new VaccinationRecord
            {
                PetId = petId,
                DateAdministered = DateTime.Today,
                NextDueDate = DateTime.Today.AddYears(1)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VaccinationRecord model)
        {
            if (!ModelState.IsValid)
            {
                var pet = await _context.Pets.FindAsync(model.PetId);
                ViewBag.PetName = pet?.Name;
                return View(model);
            }

            var result = await _vaccinationService.CreateVaccinationAsync(model, GetCurrentUserId(), IsStaff());
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                var pet = await _context.Pets.FindAsync(model.PetId);
                ViewBag.PetName = pet?.Name;
                return View(model);
            }

            TempData["SuccessMessage"] = "Aşı kaydı başarıyla eklendi.";
            return RedirectToAction(nameof(Index), new { petId = model.PetId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _vaccinationService.GetVaccinationByIdAsync(id);
            if (record == null)
                return NotFound();

            if (!IsStaff() && record.Pet?.OwnerId != GetCurrentUserId())
                return Forbid();

            ViewBag.PetName = record.Pet?.Name;
            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VaccinationRecord model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                var pet = await _context.Pets.FindAsync(model.PetId);
                ViewBag.PetName = pet?.Name;
                return View(model);
            }

            var result = await _vaccinationService.UpdateVaccinationAsync(model, GetCurrentUserId(), IsStaff());
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                var pet = await _context.Pets.FindAsync(model.PetId);
                ViewBag.PetName = pet?.Name;
                return View(model);
            }

            TempData["SuccessMessage"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index), new { petId = model.PetId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int petId)
        {
            var result = await _vaccinationService.DeleteVaccinationAsync(id, GetCurrentUserId(), IsStaff());
            if (!result.Success)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Aşı kaydı silindi.";

            return RedirectToAction(nameof(Index), new { petId });
        }
    }
}