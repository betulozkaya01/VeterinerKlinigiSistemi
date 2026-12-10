using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Services
{
    public class VaccinationService : IVaccinationService
    {
        private readonly ApplicationDbContext _context;

        public VaccinationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<VaccinationRecord>> GetVaccinationsByPetIdAsync(int petId, string? ownerId = null)
        {
            var query = _context.VaccinationRecords
                .Include(v => v.Pet)
                .Where(v => v.PetId == petId);

            // Eğer üye sorguluyorsa sadece kendi hayvanının kayıtlarını görsün (Authorization)
            if (!string.IsNullOrEmpty(ownerId))
            {
                query = query.Where(v => v.Pet!.OwnerId == ownerId);
            }

            return await query
                .OrderByDescending(v => v.DateAdministered)
                .ToListAsync();
        }

        // 9. Gün (REST API) ve 10. Gün (MCP asi_takvimi aracı) doğrudan bu metodu çağıracak!
        public async Task<List<VaccinationRecord>> GetVaccinationsByPetNameForOwnerAsync(string petName, string ownerId)
        {
            return await _context.VaccinationRecords
                .Include(v => v.Pet)
                .Where(v => v.Pet!.OwnerId == ownerId && v.Pet.Name.ToLower() == petName.Trim().ToLower())
                .OrderByDescending(v => v.DateAdministered)
                .ToListAsync();
        }

        public async Task<VaccinationRecord?> GetVaccinationByIdAsync(int id)
        {
            return await _context.VaccinationRecords
                .Include(v => v.Pet)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<(bool Success, string ErrorMessage)> CreateVaccinationAsync(VaccinationRecord record, string userId, bool isStaff)
        {
            var pet = await _context.Pets.FindAsync(record.PetId);
            if (pet == null)
                return (false, "Evcil hayvan bulunamadı.");

            // Personel (Admin/Veteriner) değilse ve hayvan kullanıcıya ait değilse engelle
            if (!isStaff && pet.OwnerId != userId)
                return (false, "Bu evcil hayvana aşı kaydı ekleme yetkiniz yok.");

            if (record.NextDueDate.HasValue && record.NextDueDate.Value.Date <= record.DateAdministered.Date)
                return (false, "Bir sonraki doz tarihi, aşının yapıldığı tarihten ileri bir tarih olmalıdır.");

            _context.VaccinationRecords.Add(record);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        public async Task<(bool Success, string ErrorMessage)> UpdateVaccinationAsync(VaccinationRecord record, string userId, bool isStaff)
        {
            var existing = await _context.VaccinationRecords
                .Include(v => v.Pet)
                .FirstOrDefaultAsync(v => v.Id == record.Id);

            if (existing == null)
                return (false, "Aşı kaydı bulunamadı.");

            if (!isStaff && existing.Pet?.OwnerId != userId)
                return (false, "Bu aşı kaydını düzenleme yetkiniz yok.");

            if (record.NextDueDate.HasValue && record.NextDueDate.Value.Date <= record.DateAdministered.Date)
                return (false, "Bir sonraki doz tarihi, aşının yapıldığı tarihten ileri bir tarih olmalıdır.");

            existing.VaccineName = record.VaccineName;
            existing.DateAdministered = record.DateAdministered;
            existing.NextDueDate = record.NextDueDate;

            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        public async Task<(bool Success, string ErrorMessage)> DeleteVaccinationAsync(int id, string userId, bool isStaff)
        {
            var existing = await _context.VaccinationRecords
                .Include(v => v.Pet)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (existing == null)
                return (false, "Aşı kaydı bulunamadı.");

            if (!isStaff && existing.Pet?.OwnerId != userId)
                return (false, "Bu aşı kaydını silme yetkiniz yok.");

            _context.VaccinationRecords.Remove(existing);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
    }
}