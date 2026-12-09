using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinariansController : Controller
    {
        private readonly IVeterinarianService _vetService;
        private readonly IServiceManagementService _serviceManager;

        public VeterinariansController(IVeterinarianService vetService, IServiceManagementService serviceManager)
        {
            _vetService = vetService;
            _serviceManager = serviceManager;
        }

        public async Task<IActionResult> Index()
        {
            var vets = await _vetService.GetAllVeterinariansAsync();
            return View(vets);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new VeterinarianFormViewModel
            {
                AvailableServices = await _serviceManager.GetAllServicesAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VeterinarianFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableServices = await _serviceManager.GetAllServicesAsync();
                return View(model);
            }

            var result = await _vetService.CreateVeterinarianAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                model.AvailableServices = await _serviceManager.GetAllServicesAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Veteriner hekim başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vet = await _vetService.GetVeterinarianByIdAsync(id);
            if (vet == null || vet.User == null)
                return NotFound();

            var model = new VeterinarianFormViewModel
            {
                Id = vet.Id,
                FullName = vet.User.FullName,
                Email = vet.User.Email ?? string.Empty,
                Specialty = vet.Specialty,
                WorkStartTime = vet.WorkStartTime,
                WorkEndTime = vet.WorkEndTime,
                SelectedServiceIds = vet.Services.Select(s => s.Id).ToList(),
                AvailableServices = await _serviceManager.GetAllServicesAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VeterinarianFormViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                model.AvailableServices = await _serviceManager.GetAllServicesAsync();
                return View(model);
            }

            var result = await _vetService.UpdateVeterinarianAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                model.AvailableServices = await _serviceManager.GetAllServicesAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Veteriner hekim bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _vetService.DeleteVeterinarianAsync(id);
            if (!result.Success)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Veteriner hekim silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}