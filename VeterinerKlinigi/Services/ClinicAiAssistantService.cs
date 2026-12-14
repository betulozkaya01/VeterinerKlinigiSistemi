using Microsoft.EntityFrameworkCore;
using System.Text;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Services
{
    public class ClinicAiAssistantService : IClinicAiAssistantService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAppointmentService _appointmentService;

        public ClinicAiAssistantService(
            ApplicationDbContext context,
            IAppointmentService appointmentService)
        {
            _context = context;
            _appointmentService = appointmentService;
        }

        // Doğal dil sorgusunu ilgili klinik aracına (Tool) yönlendirir
        public async Task<string> AskAssistantAsync(string userPrompt)
        {
            if (string.IsNullOrWhiteSpace(userPrompt))
                return "Lütfen bana sormak istediğiniz soruyu yazın. Örn: 'Hizmet ücretleri neler?' veya 'Yarın müsait saatler neler?'";

            var prompt = userPrompt.ToLowerInvariant();

            // Tool 1: Hizmetler ve Fiyat Bilgisi
            if (prompt.Contains("hizmet") || prompt.Contains("ücret") || prompt.Contains("fiyat") || prompt.Contains("ne kadar"))
            {
                return await GetServicesSummaryToolAsync();
            }

            // Tool 2: Veteriner Hekimler ve Çalışma Saatleri
            if (prompt.Contains("veteriner") || prompt.Contains("hekim") || prompt.Contains("doktor") || prompt.Contains("uzman"))
            {
                return await GetVeterinariansToolAsync();
            }

            // Tool 3: Müsait Randevu Saatleri (Bugün veya Yarın)
            if (prompt.Contains("müsait") || prompt.Contains("boş") || prompt.Contains("saat") || prompt.Contains("randevu al"))
            {
                DateTime targetDate = prompt.Contains("yarın") ? DateTime.Today.AddDays(1) : DateTime.Today;
                return await GetAvailableSlotsToolAsync(targetDate);
            }

            // Tool 4: Aşı Takibi ve Yaklaşan/Gecikmiş Aşılar
            if (prompt.Contains("aşı") || prompt.Contains("gecik") || prompt.Contains("hatırlat"))
            {
                return await GetVaccinationsToolAsync();
            }

            // Tool 5: Klinik Genel İstatistik Özeti
            if (prompt.Contains("özet") || prompt.Contains("istatistik") || prompt.Contains("kaç") || prompt.Contains("durum"))
            {
                return await GetClinicStatsToolAsync();
            }

            return "Size şu konularda canlı veritabanı üzerinden yardımcı olabilirim:\n" +
                   "• Hizmetler ve güncel fiyat listesi ('Hizmet ücretleri neler?')\n" +
                   "• Veteriner hekimlerimiz ve uzmanlık alanları ('Veteriner hekimler kimler?')\n" +
                   "• Bugün veya yarın için müsait randevu saatleri ('Yarın müsait saatler neler?')\n" +
                   "• Yaklaşan veya gecikmiş aşı kayıtları ('Yaklaşan aşılar neler?')\n" +
                   "• Klinik genel durum özeti ('Klinik istatistik özeti ver')";
        }

        private async Task<string> GetServicesSummaryToolAsync()
        {
            var services = await _context.Services.OrderBy(s => s.Price).ToListAsync();
            if (!services.Any()) return "Sistemde henüz tanımlı bir hizmet bulunmuyor.";

            var sb = new StringBuilder("📋 **Kliniğimizdeki Güncel Hizmetler ve Ücretler:**\n\n");
            foreach (var s in services)
            {
                sb.AppendLine($"• **{s.Name}** ({s.DurationMinutes} dk) — **{s.Price:C2}**");
            }
            return sb.ToString();
        }

        private async Task<string> GetVeterinariansToolAsync()
        {
            var vets = await _context.Veterinarians.Include(v => v.User).ToListAsync();
            if (!vets.Any()) return "Sistemde kayıtlı veteriner hekim bulunmuyor.";

            var sb = new StringBuilder("🩺 **Veteriner Hekim Kadromuz:**\n\n");
            foreach (var v in vets)
            {
                sb.AppendLine($"• **Dr. {v.User?.FullName}** — Uzmanlık: *{v.Specialty}* (Mesai: {v.WorkStartTime:hh\\:mm} - {v.WorkEndTime:hh\\:mm})");
            }
            return sb.ToString();
        }

        private async Task<string> GetAvailableSlotsToolAsync(DateTime date)
        {
            var vet = await _context.Veterinarians.Include(v => v.User).FirstOrDefaultAsync();
            var service = await _context.Services.FirstOrDefaultAsync();

            if (vet == null || service == null)
                return "Müsaitlik sorgulamak için sistemde en az bir veteriner ve hizmet tanımlı olmalıdır.";

            var slots = await _appointmentService.GetAvailableSlotsAsync(vet.Id, service.Id, date);
            string dateLabel = date.Date == DateTime.Today ? "Bugün" : date.ToString("dd.MM.yyyy");

            if (!slots.Any())
                return $"📅 **{dateLabel}** tarihinde **Dr. {vet.User?.FullName}** için uygun boş saat kalmamıştır.";

            return $"📅 **{dateLabel}** ({date:dd.MM.yyyy}) tarihinde **Dr. {vet.User?.FullName}** için **{service.Name}** işlemine uygun saatler:\n\n" +
                   string.Join(", ", slots.Take(12)) + (slots.Count > 12 ? " ..." : "");
        }

        private async Task<string> GetVaccinationsToolAsync()
        {
            var limitDate = DateTime.Today.AddDays(30);
            var records = await _context.VaccinationRecords
                .Include(v => v.Pet)
                .Where(v => v.NextDueDate != null && v.NextDueDate <= limitDate)
                .OrderBy(v => v.NextDueDate)
                .ToListAsync();

            if (!records.Any())
                return "💉 Önümüzdeki 30 gün içinde yaklaşan veya gecikmiş bir aşı kaydı bulunmuyor.";

            var sb = new StringBuilder("💉 **Yaklaşan ve Gecikmiş Aşı Takip Listesi:**\n\n");
            foreach (var r in records)
            {
                string durum = r.NextDueDate!.Value.Date < DateTime.Today ? "⚠️ GECİKMİŞ" : "⏳ Yaklaşıyor";
                sb.AppendLine($"• **{r.Pet?.Name}** — {r.VaccineName} ({r.NextDueDate:dd.MM.yyyy}) [{durum}]");
            }
            return sb.ToString();
        }

        private async Task<string> GetClinicStatsToolAsync()
        {
            var petCount = await _context.Pets.CountAsync();
            var vetCount = await _context.Veterinarians.CountAsync();
            var activeAppCount = await _context.Appointments.CountAsync(a => a.Status == AppointmentStatus.Onaylandi);
            var completedAppCount = await _context.Appointments.CountAsync(a => a.Status == AppointmentStatus.Tamamlandi);

            return $"📊 **Klinik Canlı İstatistik Özeti:**\n\n" +
                   $"• Kayıtlı Hasta (Evcil Hayvan): **{petCount}**\n" +
                   $"• Aktif Veteriner Hekim: **{vetCount}**\n" +
                   $"• Bekleyen/Onaylı Randevu: **{activeAppCount}**\n" +
                   $"• Tamamlanan Muayene: **{completedAppCount}**";
        }
    }
}