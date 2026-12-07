using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // Bir hayvan sahibinin birden fazla evcil hayvanı olabilir
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();

        // Eğer kullanıcı "Veteriner" rolündeyse, hekim profiline bağlanır
        public Veterinarian? VeterinarianProfile { get; set; }
    }
}