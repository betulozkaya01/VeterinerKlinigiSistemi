using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public interface IPetService
    {
        Task<List<Pet>> GetPetsByOwnerAsync(string ownerId);
        Task<Pet?> GetPetByIdForOwnerAsync(int petId, string ownerId);
        Task CreatePetAsync(PetFormViewModel model, string ownerId);
        Task<bool> UpdatePetAsync(PetFormViewModel model, string ownerId);
        Task<(bool Success, string ErrorMessage)> DeletePetAsync(int petId, string ownerId);
    }
}