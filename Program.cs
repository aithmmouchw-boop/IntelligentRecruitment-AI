using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Garde les journaux dans le terminal ; l'écriture Windows Event Log peut
// échouer sous un compte sans droits administrateur et interrompre le démarrage.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddFilter("System.Net.Http.HttpClient.JoobleApi", LogLevel.Warning);

// 1. Base de données MySQL/MariaDB via EF Core (base recrutement_db)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("La chaîne de connexion 'DefaultConnection' est introuvable.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
        .AddInterceptors(new MySqlInnoDbConnectionInterceptor()));

// 2. ASP.NET Core Identity avec utilisateur personnalisé et rôles
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Compatible avec les limites d'index de MySQL/MariaDB configurés en utf8mb4.
builder.Services.Configure<Microsoft.AspNetCore.Identity.IdentityOptions>(options =>
{
    options.Stores.SchemaVersion = Microsoft.AspNetCore.Identity.IdentitySchemaVersions.Version2;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Un verrouillage ou un changement de rôle ferme les sessions en 1 minute au plus.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

// 3. Injection de dépendances des services métier
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IOffreService, OffreService>();
builder.Services.AddScoped<ICandidatureService, CandidatureService>();
builder.Services.AddScoped<IEntretienService, EntretienService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ITechnicienService, TechnicienService>();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient("JoobleApi");
builder.Services.AddScoped<IJoobleApiService, JoobleApiService>();

// 4. Contrôleurs et vues MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. Initialisation des rôles, comptes internes (user-secrets) et référentiels
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await DbInitializer.SeedAsync(scope.ServiceProvider, app.Configuration);
}

// 6. Pipeline HTTP et middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error500");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/ErrorStatus", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
