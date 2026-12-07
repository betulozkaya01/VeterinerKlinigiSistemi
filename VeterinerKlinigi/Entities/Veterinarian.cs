using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Entities
{
    public class Veterinarian
    {
        public int Id { get; set; }

        // IdentityUser ile bağlantı (Veteriner giriş yapıp kendi randevularını yönetebilsin diye)
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        public string Specialty { get; set; } = string.Empty; // Örn: Küçük Hayvan, Cerrahi, Dermatoloji

        // Müsaitlik / Çalışma Saatleri (Örn: 09:00 - 18:00)
        [Required]
        public TimeSpan WorkStartTime { get; set; } = new TimeSpan(9, 0, 0);

        [Required]
        public TimeSpan WorkEndTime { get; set; } = new TimeSpan(18, 0, 0);

        // Hekimin verebildiği hizmetler
        public ICollection<Service> Services { get; set; } = new List<Service>();

        // Hekime alınan randevular
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}