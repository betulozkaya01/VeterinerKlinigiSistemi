using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinigi.Entities
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty; // Örn: Genel Muayene, Kuduz Aşısı

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
        public int DurationMinutes { get; set; } // Çakışma kontrolü için dakika bazlı süre

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100000, ErrorMessage = "Geçerli bir ücret giriniz.")]
        public decimal Price { get; set; }

        // Bu hizmeti verebilen veterinerler (Çoka-Çok ilişki)
        public ICollection<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();
    }
}
