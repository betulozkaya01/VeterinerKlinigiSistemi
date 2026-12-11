using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinigi.Entities
{
    public enum AppointmentStatus
    {
        Bekliyor,
        Onaylandi,
        Tamamlandi,
        IptalEdildi
    }

    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        [Required]
        public int VeterinarianId { get; set; }
        public Veterinarian? Veterinarian { get; set; }

        [Required]
        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Bekliyor;

        [StringLength(1000)]
        public string? ExaminationNote { get; set; }
    }
}