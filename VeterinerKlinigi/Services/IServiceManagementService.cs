using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Services
{
    public interface IServiceManagementService
    {
        Task<List<Service>> GetAllServicesAsync();
        Task<Service?> GetServiceByIdAsync(int id);
        Task CreateServiceAsync(Service service);
        Task UpdateServiceAsync(Service service);
        Task<(bool Success, string ErrorMessage)> DeleteServiceAsync(int id);
    }
}