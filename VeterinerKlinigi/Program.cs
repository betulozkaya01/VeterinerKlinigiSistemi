using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Entities;
using VeterinerKlinigi.Services;

// PostgreSQL DateTime uyumluluğu için kritik ayar
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı (PostgreSQL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' bulunamadı.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Identity ve Rol Ayarları ("sau" şifresini kabul edecek şekilde)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Giriş/Yetkisiz erişim yönlendirme yolları
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddScoped<VeterinerKlinigi.Services.IServiceManagementService, VeterinerKlinigi.Services.ServiceManagementService>();

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddScoped<VeterinerKlinigi.Services.IVeterinarianService, VeterinerKlinigi.Services.VeterinarianService>();
builder.Services.AddScoped<VeterinerKlinigi.Services.IPetService, VeterinerKlinigi.Services.PetService>();
builder.Services.AddScoped<VeterinerKlinigi.Services.IVaccinationService, VeterinerKlinigi.Services.VaccinationService>();
builder.Services.AddScoped<VeterinerKlinigi.Services.IAppointmentService, VeterinerKlinigi.Services.AppointmentService>();
builder.Services.AddScoped<IClinicAiAssistantService, ClinicAiAssistantService>();
var app = builder.Build();

// Uygulama başlarken rolleri ve Admin hesabını otomatik oluştur
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbInitializer.InitializeAsync(services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Kimlik doğrulama (Önce bu!)
app.UseAuthorization();  // Yetkilendirme (Sonra bu!)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();