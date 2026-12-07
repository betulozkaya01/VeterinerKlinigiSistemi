using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Entities
{
    public class VaccinationRecord
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        public string VaccineName { get; set; } = string.Empty; // Örn: Karma Aşı, Kuduz

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateAdministered { get; set; } // Yapıldığı tarih

        [DataType(DataType.Date)]
        public DateTime? NextDueDate { get; set; } // Bir sonraki doz tarihi
    }
}