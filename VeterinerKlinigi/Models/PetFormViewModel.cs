using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class PetFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür bilgisi zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Tür (Örn: Kedi, Köpek, Kuş)")]
        public string Species { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Irk (Örn: Tekir, Golden)")]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-1);

        [Required(ErrorMessage = "Kilo bilgisi zorunludur.")]
        [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Fotoğraf (İsteğe Bağlı)")]
        public IFormFile? PhotoFile { get; set; }

        public string? ExistingPhotoUrl { get; set; }
    }
}