using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Entities
{
    public class Pet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür bilgisi zorunludur.")]
        [StringLength(50)]
        public string Species { get; set; } = string.Empty; // Örn: Kedi, Köpek, Kuş

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(50)]
        public string Breed { get; set; } = string.Empty; // Örn: Tekir, Golden Retriever

        [Required]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required]
        [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
        public double Weight { get; set; }

        public string? PhotoUrl { get; set; } // İsteğe bağlı fotoğraf

        // Hayvan Sahibi (Foreign Key)
        [Required]
        public string OwnerId { get; set; } = string.Empty;
        public ApplicationUser? Owner { get; set; }

        public ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}