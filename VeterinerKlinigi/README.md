# 🐾 Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci Numarası:** [G221210061]
- **Adı Soyadı:** [HATİCE BETÜL ÖZKAYA]
- **Ders Grubu:** [2.ÖĞRETİM A GRUBU]
- **GitHub Bağlantısı:** https://github.com/betulozkaya01/VeterinerKlinigiSistemi

---

## 📌 Proje Tanıtımı

Bu proje, ASP.NET Core MVC (.NET 10), Entity Framework Core (Code-First) ve PostgreSQL kullanılarak geliştirilmiş rol tabanlı bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir.

Sistem üç farklı kullanıcı rolünü destekler:
- **Admin:** Hizmet ve veteriner hekim CRUD işlemleri, çalışma saatleri yönetimi, finansal raporlar ve Chart.js grafik analizi.
- **Veteriner:** Kendisine atanmış randevuların takvimi, tarih filtreleme, muayene notu (`ExaminationNote`) girişi ve randevu tamamlama.
- **Uye (Evcil Hayvan Sahibi):** Evcil hayvan profili ve fotoğraf yönetimi (`wwwroot/images/pets`), aşı karnesi takibi (gecikmiş/yaklaşan uyarıları) ve hizmet süresine göre dinamik randevu alma.

### Kullanılan Teknolojiler
- C# / .NET 10 (ASP.NET Core MVC & Web API)
- Entity Framework Core (Code-First) & PostgreSQL (`UseNpgsql`)
- ASP.NET Core Identity (Rol Tabanlı Yetkilendirme / RBAC)
- Bootstrap 5, Chart.js & Vanilla JavaScript

---

## 🗄️ Veritabanı Modeli (ER Diyagramı)

Uygulama Code-First yaklaşımıyla kurgulanmış olup ilk çalıştırmada Migration ve başlangıç verileri (`SeedData`) PostgreSQL üzerinde otomatik olarak oluşturulur.

```mermaid
erDiagram
    ApplicationUser ||--o{ Pet : "sahiptir (OwnerId)"
    ApplicationUser ||--o| Veterinarian : "hesap (UserId)"
    Pet ||--o{ VaccinationRecord : "asi kayitlari"
    Pet ||--o{ Appointment : "randevulari"
    Veterinarian ||--o{ Appointment : "bakar"
    Service ||--o{ Appointment : "hizmet turu"

    ApplicationUser {
        string Id PK
        string FullName
        string Email
    }
    Veterinarian {
        int Id PK
        string UserId FK
        string Specialty
        TimeSpan WorkStartTime
        TimeSpan WorkEndTime
    }
    Service {
        int Id PK
        string Name
        string Description
        int DurationMinutes
        decimal Price
    }
    Pet {
        int Id PK
        string OwnerId FK
        string Name
        string Species
        string Breed
        double Weight
        string ImagePath
    }
    VaccinationRecord {
        int Id PK
        int PetId FK
        string VaccineName
        DateTime DateAdministered
        DateTime NextDueDate
    }
    Appointment {
        int Id PK
        int PetId FK
        int VeterinarianId FK
        int ServiceId FK
        DateTime AppointmentDate
        DateTime EndDate
        decimal Price
        AppointmentStatus Status
        string ExaminationNote
    }