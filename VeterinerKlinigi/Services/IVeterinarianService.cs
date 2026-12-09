using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public interface IVeterinarianService
    {
        Task<List<Veterinarian>> GetAllVeterinariansAsync();
        Task<Veterinarian?> GetVeterinarianByIdAsync(int id);
        Task<(bool Success, string ErrorMessage)> CreateVeterinarianAsync(VeterinarianFormViewModel model);
        Task<(bool Success, string ErrorMessage)> UpdateVeterinarianAsync(VeterinarianFormViewModel model);
        Task<(bool Success, string ErrorMessage)> DeleteVeterinarianAsync(int id);
    }
}