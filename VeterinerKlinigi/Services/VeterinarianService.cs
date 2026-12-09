using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class VeterinarianService : IVeterinarianService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VeterinarianService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<List<Veterinarian>> GetAllVeterinariansAsync()
        {
            return await _context.Veterinarians
                .Include(v => v.User)
                .Include(v => v.Services)
                .OrderBy(v => v.User!.FullName)
                .ToListAsync();
        }

        public async Task<Veterinarian?> GetVeterinarianByIdAsync(int id)
        {
            return await _context.Veterinarians
                .Include(v => v.User)
                .Include(v => v.Services)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<(bool Success, string ErrorMessage)> CreateVeterinarianAsync(VeterinarianFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
                return (false, "Yeni veteriner kaydı için şifre belirlenmesi zorunludur.");

            if (model.WorkEndTime <= model.WorkStartTime)
                return (false, "Mesai bitiş saati, başlangıç saatinden sonra olmalıdır.");

            // 1. Identity kullanıcısını oluştur ve "Veteriner" rolü ata
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                EmailConfirmed = true
            };

            var userResult = await _userManager.CreateAsync(user, model.Password);
            if (!userResult.Succeeded)
            {
                var errors = string.Join(" ", userResult.Errors.Select(e => e.Description));
                return (false, errors);
            }

            await _userManager.AddToRoleAsync(user, "Veteriner");

            // 2. Seçilen hizmetleri getir
            var selectedServices = await _context.Services
                .Where(s => model.SelectedServiceIds.Contains(s.Id))
                .ToListAsync();

            // 3. Veteriner profilini kaydet
            var veterinarian = new Veterinarian
            {
                UserId = user.Id,
                Specialty = model.Specialty,
                WorkStartTime = model.WorkStartTime,
                WorkEndTime = model.WorkEndTime,
                Services = selectedServices
            };

            _context.Veterinarians.Add(veterinarian);
            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }

        public async Task<(bool Success, string ErrorMessage)> UpdateVeterinarianAsync(VeterinarianFormViewModel model)
        {
            if (model.WorkEndTime <= model.WorkStartTime)
                return (false, "Mesai bitiş saati, başlangıç saatinden sonra olmalıdır.");

            var vet = await _context.Veterinarians
                .Include(v => v.User)
                .Include(v => v.Services)
                .FirstOrDefaultAsync(v => v.Id == model.Id);

            if (vet == null || vet.User == null)
                return (false, "Veteriner hekim bulunamadı.");

            // Kullanıcı bilgilerini güncelle
            vet.User.FullName = model.FullName;
            vet.User.Email = model.Email;
            vet.User.UserName = model.Email;
            await _userManager.UpdateAsync(vet.User);

            // Eğer yeni şifre girilmişse şifreyi de güncelle
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(vet.User);
                await _userManager.ResetPasswordAsync(vet.User, token, model.Password);
            }

            // Veteriner profilini ve hizmetlerini güncelle
            vet.Specialty = model.Specialty;
            vet.WorkStartTime = model.WorkStartTime;
            vet.WorkEndTime = model.WorkEndTime;

            vet.Services.Clear();
            var selectedServices = await _context.Services
                .Where(s => model.SelectedServiceIds.Contains(s.Id))
                .ToListAsync();

            foreach (var service in selectedServices)
            {
                vet.Services.Add(service);
            }

            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        public async Task<(bool Success, string ErrorMessage)> DeleteVeterinarianAsync(int id)
        {
            var vet = await _context.Veterinarians
                .Include(v => v.User)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vet == null)
                return (false, "Veteriner hekim bulunamadı.");

            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.VeterinarianId == id);
            if (hasAppointments)
                return (false, "Bu hekime ait randevu kayıtları bulunduğu için silinemez.");

            var user = vet.User;
            _context.Veterinarians.Remove(vet);
            await _context.SaveChangesAsync();

            if (user != null)
                await _userManager.DeleteAsync(user);

            return (true, string.Empty);
        }
    }
}