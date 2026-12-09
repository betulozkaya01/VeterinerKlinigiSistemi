using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Services
{
    public class ServiceManagementService : IServiceManagementService
    {
        private readonly ApplicationDbContext _context;

        public ServiceManagementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Service>> GetAllServicesAsync()
        {
            return await _context.Services
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Service?> GetServiceByIdAsync(int id)
        {
            return await _context.Services.FindAsync(id);
        }

        public async Task CreateServiceAsync(Service service)
        {
            _context.Services.Add(service);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateServiceAsync(Service service)
        {
            _context.Services.Update(service);
            await _context.SaveChangesAsync();
        }

        public async Task<(bool Success, string ErrorMessage)> DeleteServiceAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
                return (false, "Hizmet bulunamadı.");

            // Bu hizmete bağlı randevu varsa silmeye izin verme (Restrict hatasını önler)
            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.ServiceId == id);
            if (hasAppointments)
                return (false, "Bu hizmete ait randevu kayıtları bulunduğu için silinemez.");

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
    }
}