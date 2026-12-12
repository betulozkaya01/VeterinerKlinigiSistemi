using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAppointmentsByOwnerAsync(string ownerId)
        {
            return await _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                    .ThenInclude(v => v!.User)
                .Include(a => a.Service)
                .Where(a => a.Pet!.OwnerId == ownerId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetAllAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Pet)
                    .ThenInclude(p => p!.Owner)
                .Include(a => a.Veterinarian)
                    .ThenInclude(v => v!.User)
                .Include(a => a.Service)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        // Giriş yapan veteriner hekimin kendi randevularını getirir
        public async Task<List<Appointment>> GetAppointmentsByVeterinarianUserIdAsync(string vetUserId, DateTime? dateFilter = null)
        {
            var query = _context.Appointments
                .Include(a => a.Pet)
                    .ThenInclude(p => p!.Owner)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service)
                .Where(a => a.Veterinarian!.UserId == vetUserId);

            if (dateFilter.HasValue)
            {
                query = query.Where(a => a.AppointmentDate.Date == dateFilter.Value.Date);
            }

            return await query
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        // Sadece ilgili veteriner hekime ait randevuyu getirir (IDOR güvenliği)
        public async Task<Appointment?> GetAppointmentByIdForVetAsync(int appointmentId, string vetUserId)
        {
            return await _context.Appointments
                .Include(a => a.Pet)
                    .ThenInclude(p => p!.Owner)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Veterinarian!.UserId == vetUserId);
        }

        public async Task<List<string>> GetAvailableSlotsAsync(int veterinarianId, int serviceId, DateTime date)
        {
            var vet = await _context.Veterinarians.FindAsync(veterinarianId);
            var service = await _context.Services.FindAsync(serviceId);

            if (vet == null || service == null || date.Date < DateTime.Today)
                return new List<string>();

            var existingAppointments = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.VeterinarianId == veterinarianId
                            && a.AppointmentDate.Date == date.Date
                            && a.Status != AppointmentStatus.IptalEdildi)
                .ToListAsync();

            var availableSlots = new List<string>();
            TimeSpan currentSlot = vet.WorkStartTime;
            TimeSpan duration = TimeSpan.FromMinutes(service.DurationMinutes);

            while (currentSlot + duration <= vet.WorkEndTime)
            {
                DateTime slotStart = date.Date.Add(currentSlot);
                DateTime slotEnd = slotStart.Add(duration);

                if (slotStart > DateTime.Now)
                {
                    bool hasConflict = existingAppointments.Any(existing =>
                    {
                        DateTime existingStart = existing.AppointmentDate;
                        DateTime existingEnd = existing.EndDate > existingStart
                            ? existing.EndDate
                            : existingStart.AddMinutes(existing.Service?.DurationMinutes ?? 30);

                        return slotStart < existingEnd && slotEnd > existingStart;
                    });

                    if (!hasConflict)
                    {
                        availableSlots.Add(currentSlot.ToString(@"hh\:mm"));
                    }
                }

                currentSlot = currentSlot.Add(TimeSpan.FromMinutes(15));
            }

            return availableSlots;
        }

        public async Task<(bool Success, string ErrorMessage, Appointment? CreatedAppointment)> CreateAppointmentAsync(
            int petId, int veterinarianId, int serviceId, DateTime appointmentDateTime, string ownerId)
        {
            if (appointmentDateTime <= DateTime.Now)
                return (false, "Geçmiş bir tarih veya saate randevu alınamaz.", null);

            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == petId && p.OwnerId == ownerId);
            if (pet == null)
                return (false, "Seçilen evcil hayvan bulunamadı veya size ait değil.", null);

            var vet = await _context.Veterinarians.FindAsync(veterinarianId);
            if (vet == null)
                return (false, "Seçilen veteriner hekim bulunamadı.", null);

            var service = await _context.Services.FindAsync(serviceId);
            if (service == null)
                return (false, "Seçilen hizmet bulunamadı.", null);

            TimeSpan startTime = appointmentDateTime.TimeOfDay;
            TimeSpan endTime = startTime.Add(TimeSpan.FromMinutes(service.DurationMinutes));

            if (startTime < vet.WorkStartTime || endTime > vet.WorkEndTime)
            {
                return (false, $"Seçilen veterinerin çalışma saatleri {vet.WorkStartTime:hh\\:mm} - {vet.WorkEndTime:hh\\:mm} arasındadır. Hizmet süresi ({service.DurationMinutes} dk) mesai dışına taşıyor.", null);
            }

            DateTime newStart = appointmentDateTime;
            DateTime newEnd = newStart.AddMinutes(service.DurationMinutes);

            var sameDayAppointments = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.VeterinarianId == veterinarianId
                            && a.AppointmentDate.Date == appointmentDateTime.Date
                            && a.Status != AppointmentStatus.IptalEdildi)
                .ToListAsync();

            bool isConflict = sameDayAppointments.Any(existing =>
            {
                DateTime existingStart = existing.AppointmentDate;
                DateTime existingEnd = existing.EndDate > existingStart
                    ? existing.EndDate
                    : existingStart.AddMinutes(existing.Service?.DurationMinutes ?? 30);

                return newStart < existingEnd && newEnd > existingStart;
            });

            if (isConflict)
                return (false, "Seçilen veterinerin bu saat aralığında başka bir randevusu bulunmaktadır. Lütfen farklı bir saat seçiniz.", null);

            var appointment = new Appointment
            {
                PetId = petId,
                VeterinarianId = veterinarianId,
                ServiceId = serviceId,
                AppointmentDate = newStart,
                EndDate = newEnd,
                Price = service.Price,
                Status = AppointmentStatus.Onaylandi
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return (true, string.Empty, appointment);
        }

        // Veteriner hekimin muayene notunu kaydedip randevuyu Tamamlandi durumuna alması
        public async Task<(bool Success, string ErrorMessage)> CompleteAppointmentWithNoteAsync(
            int appointmentId, string vetUserId, string examinationNote)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Veterinarian)
                .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Veterinarian!.UserId == vetUserId);

            if (appointment == null)
                return (false, "Randevu bulunamadı veya bu randevuya işlem yapma yetkiniz yok.");

            if (appointment.Status == AppointmentStatus.IptalEdildi)
                return (false, "İptal edilmiş bir randevu tamamlanamaz.");

            appointment.ExaminationNote = examinationNote?.Trim();
            appointment.Status = AppointmentStatus.Tamamlandi;

            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        public async Task<(bool Success, string ErrorMessage)> CancelAppointmentAsync(int appointmentId, string userId, bool isStaff)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
                return (false, "Randevu bulunamadı.");

            if (!isStaff && appointment.Pet?.OwnerId != userId)
                return (false, "Bu randevuyu iptal etme yetkiniz yok.");

            if (appointment.Status == AppointmentStatus.Tamamlandi)
                return (false, "Tamamlanmış bir randevu iptal edilemez.");

            if (appointment.Status == AppointmentStatus.IptalEdildi)
                return (false, "Bu randevu zaten iptal edilmiş.");

            appointment.Status = AppointmentStatus.IptalEdildi;
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
    }
}