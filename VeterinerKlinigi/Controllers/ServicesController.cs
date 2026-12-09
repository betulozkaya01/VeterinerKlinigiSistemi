using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServicesController : Controller
    {
        private readonly IServiceManagementService _serviceManager;

        public ServicesController(IServiceManagementService serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // Listeleme (Read)
        public async Task<IActionResult> Index()
        {
            var services = await _serviceManager.GetAllServicesAsync();
            return View(services);
        }

        // Yeni Ekleme Sayfası (Create - GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Yeni Ekleme İşlemi (Create - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service service)
        {
            if (!ModelState.IsValid)
                return View(service);

            await _serviceManager.CreateServiceAsync(service);
            TempData["SuccessMessage"] = "Hizmet başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // Düzenleme Sayfası (Update - GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _serviceManager.GetServiceByIdAsync(id);
            if (service == null)
                return NotFound();

            return View(service);
        }

        // Düzenleme İşlemi (Update - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service service)
        {
            if (id != service.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(service);

            await _serviceManager.UpdateServiceAsync(service);
            TempData["SuccessMessage"] = "Hizmet başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Silme İşlemi (Delete - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _serviceManager.DeleteServiceAsync(id);
            if (!result.Success)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Hizmet silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}