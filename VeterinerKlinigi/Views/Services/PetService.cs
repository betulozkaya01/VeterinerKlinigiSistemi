using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class PetService : IPetService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PetService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<List<Pet>> GetPetsByOwnerAsync(string ownerId)
        {
            return await _context.Pets
                .Include(p => p.VaccinationRecords)
                .Where(p => p.OwnerId == ownerId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Pet?> GetPetByIdForOwnerAsync(int petId, string ownerId)
        {
            // Sadece giriş yapan kullanıcıya ait olan hayvanı getirir (IDOR güvenliği)
            return await _context.Pets
                .Include(p => p.VaccinationRecords)
                .Include(p => p.Appointments)
                .FirstOrDefaultAsync(p => p.Id == petId && p.OwnerId == ownerId);
        }

        public async Task CreatePetAsync(PetFormViewModel model, string ownerId)
        {
            string? photoUrl = await SavePhotoAsync(model.PhotoFile);

            var pet = new Pet
            {
                Name = model.Name,
                Species = model.Species,
                Breed = model.Breed,
                BirthDate = model.BirthDate,
                Weight = model.Weight,
                PhotoUrl = photoUrl,
                OwnerId = ownerId
            };

            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdatePetAsync(PetFormViewModel model, string ownerId)
        {
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == model.Id && p.OwnerId == ownerId);
            if (pet == null)
                return false;

            pet.Name = model.Name;
            pet.Species = model.Species;
            pet.Breed = model.Breed;
            pet.BirthDate = model.BirthDate;
            pet.Weight = model.Weight;

            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                pet.PhotoUrl = await SavePhotoAsync(model.PhotoFile);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string ErrorMessage)> DeletePetAsync(int petId, string ownerId)
        {
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == petId && p.OwnerId == ownerId);
            if (pet == null)
                return (false, "Evcil hayvan bulunamadı veya bu işlem için yetkiniz yok.");

            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.PetId == petId);
            if (hasAppointments)
                return (false, "Bu evcil hayvana ait randevu kayıtları bulunduğu için silinemez.");

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        private async Task<string?> SavePhotoAsync(IFormFile? photoFile)
        {
            if (photoFile == null || photoFile.Length == 0)
                return null;

            string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "pets");
            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(photoFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await photoFile.CopyToAsync(fileStream);
            }

            return "/images/pets/" + uniqueFileName;
        }
    }
}