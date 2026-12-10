using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Services
{
    public interface IVaccinationService
    {
        Task<List<VaccinationRecord>> GetVaccinationsByPetIdAsync(int petId, string? ownerId = null);
        Task<List<VaccinationRecord>> GetVaccinationsByPetNameForOwnerAsync(string petName, string ownerId);
        Task<VaccinationRecord?> GetVaccinationByIdAsync(int id);
        Task<(bool Success, string ErrorMessage)> CreateVaccinationAsync(VaccinationRecord record, string userId, bool isStaff);
        Task<(bool Success, string ErrorMessage)> UpdateVaccinationAsync(VaccinationRecord record, string userId, bool isStaff);
        Task<(bool Success, string ErrorMessage)> DeleteVaccinationAsync(int id, string userId, bool isStaff);
    }
}