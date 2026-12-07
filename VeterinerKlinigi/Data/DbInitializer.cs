using Microsoft.AspNetCore.Identity;
using VeterinerKlinigi.Entities;

namespace VeterinerKlinigi.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Rolleri oluştur
            string[] roles = { "Admin", "Veteriner", "Uye" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Zorunlu Admin kullanıcısını oluştur
            string adminEmail = "g221210061@sakarya.edu.tr";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Sistem Yöneticisi",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "sau");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Örnek başlangıç hizmetleri (Veritabanı boşsa ekle)
            if (!context.Services.Any())
            {
                context.Services.AddRange(
                    new Service { Name = "Genel Muayene", Description = "Detaylı fiziksel muayene ve sağlık kontrolü", DurationMinutes = 30, Price = 500 },
                    new Service { Name = "Karma Aşı Uygulaması", Description = "Yıllık koruyucu karma aşı", DurationMinutes = 20, Price = 650 },
                    new Service { Name = "Diş Temizliği", Description = "Ultrasonik diş taşı temizliği", DurationMinutes = 45, Price = 1200 },
                    new Service { Name = "Kısırlaştırma Operasyonu", Description = "Cerrahi kısırlaştırma işlemi", DurationMinutes = 90, Price = 3500 }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}