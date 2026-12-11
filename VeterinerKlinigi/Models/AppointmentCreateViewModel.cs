using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class AppointmentCreateViewModel
    {
        [Required(ErrorMessage = "Lütfen bir evcil hayvan seçiniz.")]
        [Display(Name = "Evcil Hayvan")]
        public int PetId { get; set; }

        [Required(ErrorMessage = "Lütfen bir veteriner hekim seçiniz.")]
        [Display(Name = "Veteriner Hekim")]
        public int VeterinarianId { get; set; }

        [Required(ErrorMessage = "Lütfen bir hizmet türü seçiniz.")]
        [Display(Name = "Hizmet / İşlem")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Randevu Tarihi")]
        public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Randevu saati zorunludur.")]
        [Display(Name = "Randevu Saati")]
        public string SelectedTime { get; set; } = "09:00";

        public List<SelectListItem> Pets { get; set; } = new();
        public List<SelectListItem> Veterinarians { get; set; } = new();
        public List<SelectListItem> Services { get; set; } = new();
        public List<string> AvailableSlots { get; set; } = new();
    }
}