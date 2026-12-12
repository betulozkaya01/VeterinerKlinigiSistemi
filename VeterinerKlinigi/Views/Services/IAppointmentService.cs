using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Services
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAppointmentsByOwnerAsync(string ownerId);
        Task<List<Appointment>> GetAllAppointmentsAsync();
        Task<List<Appointment>> GetAppointmentsByVeterinarianUserIdAsync(string vetUserId, DateTime? dateFilter = null);
        Task<Appointment?> GetAppointmentByIdForVetAsync(int appointmentId, string vetUserId);
        Task<List<string>> GetAvailableSlotsAsync(int veterinarianId, int serviceId, DateTime date);
        Task<(bool Success, string ErrorMessage, Appointment? CreatedAppointment)> CreateAppointmentAsync(
            int petId, int veterinarianId, int serviceId, DateTime appointmentDateTime, string ownerId);
        Task<(bool Success, string ErrorMessage)> CompleteAppointmentWithNoteAsync(
            int appointmentId, string vetUserId, string examinationNote);
        Task<(bool Success, string ErrorMessage)> CancelAppointmentAsync(int appointmentId, string userId, bool isStaff);
    }
}