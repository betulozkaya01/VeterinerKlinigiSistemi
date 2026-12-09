using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Models
{
    public class VeterinarianFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [Display(Name = "Hekim Adı Soyadı")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta (Giriş Adresi)")]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string Specialty { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Mesai Başlangıç Saati")]
        public TimeSpan WorkStartTime { get; set; } = new TimeSpan(9, 0, 0);

        [Required]
        [Display(Name = "Mesai Bitiş Saati")]
        public TimeSpan WorkEndTime { get; set; } = new TimeSpan(18, 0, 0);

        [Display(Name = "Verebildiği Hizmetler")]
        public List<int> SelectedServiceIds { get; set; } = new List<int>();

        // Ekranda checkbox listesi gösterebilmek için tüm hizmetler
        public List<Service> AvailableServices { get; set; } = new List<Service>();
    }
}