using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api
{
    [Route("api/clinic")]
    [ApiController]
    public class ClinicApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAppointmentService _appointmentService;
        private readonly IVaccinationService _vaccinationService;

        public ClinicApiController(
            ApplicationDbContext context,
            IAppointmentService appointmentService,
            IVaccinationService vaccinationService)
        {
            _context = context;
            _appointmentService = appointmentService;
            _vaccinationService = vaccinationService;
        }

        // 1. LINQ Filtreli Hizmet Listesi
        // Örnek: GET /api/clinic/services?search=Aşı&maxPrice=1000
        [HttpGet("services")]
        public async Task<IActionResult> GetServices([FromQuery] string? search, [FromQuery] decimal? maxPrice)
        {
            var query = _context.Services.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.Name.Contains(search) || (s.Description != null && s.Description.Contains(search)));
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(s => s.Price <= maxPrice.Value);
            }

            var result = await query
                .OrderBy(s => s.Price)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Description,
                    s.DurationMinutes,
                    s.Price
                })
                .ToListAsync();

            return Ok(result);
        }

        // 2. LINQ Filtreli Veteriner Hekimler (Uzmanlık ve Çalışma Saatleri)
        // Örnek: GET /api/clinic/veterinarians?specialty=Cerrahi
        [HttpGet("veterinarians")]
        public async Task<IActionResult> GetVeterinarians([FromQuery] string? specialty)
        {
            var query = _context.Veterinarians
                .Include(v => v.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(specialty))
            {
                query = query.Where(v => v.Specialty.Contains(specialty));
            }

            var result = await query
                .Select(v => new
                {
                    v.Id,
                    FullName = v.User != null ? v.User.FullName : "Belirtilmemiş",
                    v.Specialty,
                    WorkHours = $"{v.WorkStartTime:hh\\:mm} - {v.WorkEndTime:hh\\:mm}"
                })
                .ToListAsync();

            return Ok(result);
        }

        // 3. Dinamik Müsait Randevu Saatleri (Mevcut Servis Katmanını Kullanır)
        // Örnek: GET /api/clinic/available-slots?vetId=1&serviceId=1&date=2026-12-20
        [HttpGet("available-slots")]
        public async Task<IActionResult> GetAvailableSlots(
            [FromQuery] int vetId,
            [FromQuery] int serviceId,
            [FromQuery] DateTime date)
        {
            if (vetId <= 0 || serviceId <= 0)
                return BadRequest(new { message = "Geçerli bir veteriner ID ve hizmet ID giriniz." });

            var slots = await _appointmentService.GetAvailableSlotsAsync(vetId, serviceId, date);
            return Ok(new
            {
                VeterinarianId = vetId,
                ServiceId = serviceId,
                Date = date.ToString("yyyy-MM-dd"),
                AvailableSlots = slots
            });
        }

        // 4. LINQ Filtreli Randevu Raporu (Tarih, Durum ve Veteriner Bazlı)
        // Örnek: GET /api/clinic/appointments?status=Tamamlandi&vetId=1
        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointments(
            [FromQuery] int? vetId,
            [FromQuery] AppointmentStatus? status,
            [FromQuery] DateTime? date)
        {
            var query = _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian).ThenInclude(v => v!.User)
                .Include(a => a.Service)
                .AsQueryable();

            if (vetId.HasValue)
                query = query.Where(a => a.VeterinarianId == vetId.Value);

            if (status.HasValue)
                query = query.Where(a => a.Status == status.Value);

            if (date.HasValue)
                query = query.Where(a => a.AppointmentDate.Date == date.Value.Date);

            var result = await query
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    PetName = a.Pet != null ? a.Pet.Name : "-",
                    PetSpecies = a.Pet != null ? a.Pet.Species : "-",
                    Veterinarian = a.Veterinarian != null && a.Veterinarian.User != null ? a.Veterinarian.User.FullName : "-",
                    Service = a.Service != null ? a.Service.Name : "-",
                    AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd HH:mm"),
                    Status = a.Status.ToString(),
                    a.Price,
                    a.ExaminationNote
                })
                .ToListAsync();

            return Ok(result);
        }

        // 5. Yaklaşan veya Gecikmiş Aşı Takip Listesi (LINQ)
        // Örnek: GET /api/clinic/vaccinations/upcoming?days=30
        [HttpGet("vaccinations/upcoming")]
        public async Task<IActionResult> GetUpcomingVaccinations([FromQuery] int days = 30)
        {
            var limitDate = DateTime.Today.AddDays(days);

            var list = await _context.VaccinationRecords
                .Include(v => v.Pet).ThenInclude(p => p!.Owner)
                .Where(v => v.NextDueDate != null && v.NextDueDate <= limitDate)
                .OrderBy(v => v.NextDueDate)
                .Select(v => new
                {
                    v.Id,
                    PetName = v.Pet != null ? v.Pet.Name : "-",
                    OwnerName = v.Pet != null && v.Pet.Owner != null ? v.Pet.Owner.FullName : "-",
                    v.VaccineName,
                    NextDueDate = v.NextDueDate!.Value.ToString("yyyy-MM-dd"),
                    IsOverdue = v.NextDueDate.Value.Date < DateTime.Today
                })
                .ToListAsync();

            return Ok(list);
        }
    }
}