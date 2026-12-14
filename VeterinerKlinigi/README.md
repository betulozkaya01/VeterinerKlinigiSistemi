# 🐾 Veteriner Kliniği Randevu ve Hasta Takip Sistemi

ASP.NET Core MVC (.NET 10), Entity Framework Core (Code-First) ve ASP.NET Core Identity kullanılarak geliştirilmiş rol tabanlı veteriner klinik yönetim sistemidir.

## 🚀 Öne Çıkan Özellikler
- **Rol Tabanlı Yetkilendirme (RBAC):** `Admin`, `Veteriner` ve `Uye` rolleri ile tam izole ekranlar ve IDOR sahiplik güvenliği.
- **Akıllı Randevu Motoru:** Hizmet süresine (`DurationMinutes`) göre dinamik müsait saat hesaplama ve hekim çalışma saati / çakışma kontrolü.
- **Hasta & Aşı Takip Modülü:** Evcil hayvan profili, fotoğraf yükleme, aşı karnesi ve gecikmiş/yaklaşan aşı uyarı rozetleri.
- **Veteriner Hekim Paneli:** Günlük randevu takvimi, tarih filtreleme ve muayene bulgusu/notu girişi.
- **REST API Katmanı:** LINQ filtrelemeli JSON uç noktaları (`/api/clinic/services`, `/veterinarians`, `/appointments`, `/available-slots`, `/vaccinations/upcoming`).
- **AI / MCP Klinik Asistanı:** Doğal dil sorularını servis araçlarına yönlendiren canlı veritabanı destekli sohbet arayüzü.

## 🛠️ Kullanılan Teknolojiler
- C# / .NET 10 (ASP.NET Core MVC & Web API)
- Entity Framework Core (Code-First) & SQLite / PostgreSQL
- ASP.NET Core Identity
- Bootstrap 5 & Vanilla JavaScript (Fetch API)