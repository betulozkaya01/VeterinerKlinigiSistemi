using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Uye")]
    public class PetsController : Controller
    {
        private readonly IPetService _petService;
        private readonly UserManager<ApplicationUser> _userManager;

        public PetsController(IPetService petService, UserManager<ApplicationUser> userManager)
        {
            _petService = petService;
            _userManager = userManager;
        }

        private string GetCurrentUserId() => _userManager.GetUserId(User)!;

        public async Task<IActionResult> Index()
        {
            var pets = await _petService.GetPetsByOwnerAsync(GetCurrentUserId());
            return View(pets);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PetFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _petService.CreatePetAsync(model, GetCurrentUserId());
            TempData["SuccessMessage"] = "Evcil hayvanınız başarıyla kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Başka bir üyenin hayvan ID'si yazılırsa null döner -> AccessDenied'a yönlendirir
            var pet = await _petService.GetPetByIdForOwnerAsync(id, GetCurrentUserId());
            if (pet == null)
                return Forbid();

            var model = new PetFormViewModel
            {
                Id = pet.Id,
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                BirthDate = pet.BirthDate,
                Weight = pet.Weight,
                ExistingPhotoUrl = pet.PhotoUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PetFormViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            bool updated = await _petService.UpdatePetAsync(model, GetCurrentUserId());
            if (!updated)
                return Forbid();

            TempData["SuccessMessage"] = "Evcil hayvan bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _petService.DeletePetAsync(id, GetCurrentUserId());
            if (!result.Success)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Evcil hayvan kaydı silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}