using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using Microsoft.AspNetCore.Identity;
using NorthwindWeb.Areas.Identity.Data;
using Microsoft.AspNetCore.Authentication;

//importación de librerias para email senders
using Microsoft.AspNetCore.Identity.UI.Services;
using NorthwindWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// MVC
builder.Services.AddControllersWithViews();

// Database First: DbContext generado desde Northwind
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("NorthwindConnection")
    )
);
// Después del registro existente de NorthwindContext y MVC:
builder.Services.AddRazorPages();
builder.Services.AddDbContext<ApplicationIdentityContext>(options =>
    options.UseNpgsql(builder.Configuration
        .GetConnectionString("NorthwindIdentity")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = !builder.Environment.IsDevelopment();
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationIdentityContext>();

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.CallbackPath = "/signin-google";
        options.ClientId = builder.Configuration[
            "Authentication:Google:ClientId"]!;
        options.ClientSecret = builder.Configuration[
            "Authentication:Google:ClientSecret"]!;
        options.ClaimActions.MapJsonKey(
            "urn:northwind:google_email_verified", "verified_email");
    });


//configuración del servicio del correo electronico
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

var app = builder.Build();



// Crea las tablas de Identity (AspNetUsers, AspNetRoles, etc.) si aún no existen.
using (var scope = app.Services.CreateScope())
{
    var identityDb = scope.ServiceProvider.GetRequiredService<ApplicationIdentityContext>();
    identityDb.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    await NorthwindWeb.Security.IdentitySeed.RunAsync(
        app.Services, app.Configuration);
}

//app.UseHttpsRedirection();
//app.UseRouting();
//app.UseAuthorization();

app.MapStaticAssets();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapRazorPages(); // Agrega esta línea para habilitar Razor Pages
app.Run();