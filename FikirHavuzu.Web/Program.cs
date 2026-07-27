using FikirHavuzu.Business.Services;
using FikirHavuzu.Data.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. SERVİSLER (Her zaman builder.Build() satırından ÖNCE tanımlanmalıdır!)
// =========================================================================

builder.Services.AddControllersWithViews();

// Veri tabanı bağlantısını sisteme kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Kendi yazdığımız servisleri sisteme tanıtıyoruz
builder.Services.AddScoped<KullaniciService>();
builder.Services.AddScoped<FikirService>();

// Tarayıcı hafızasını (Session) aktif ediyoruz
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 dakika işlem yapılmazsa oturum düşer
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// =========================================================================
// BU SATIRDAN SONRA YENİ BİR SERVİS KAYDEDİLEMEZ!
var app = builder.Build();
// =========================================================================


// =========================================================================
// 2. ARA KATMANLAR - MIDDLEWARES (app.Use ile başlayan yapılandırmalar)
// =========================================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Session (oturum) yönetimini burada devreye sokuyoruz
app.UseSession();

// Proje ilk çalıştığında açılacak varsayılan sayfayı Account/Login yapıyoruz
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();