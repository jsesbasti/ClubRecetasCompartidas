using System.Text.RegularExpressions;
using ClubRecetasCompartidas.Dal.Data;
using ClubRecetasCompartidas.Tools;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var conexionPlantilla = builder.Configuration.GetConnectionString("Club")
    ?? throw new InvalidOperationException("Falta cadena de conexión");

// .NET no expande los ${VARIABLE} de appsettings.json: se sustituyen aquí por variables de entorno.
var conexion = Regex.Replace(conexionPlantilla, @"\$\{(\w+)\}", m =>
    Environment.GetEnvironmentVariable(m.Groups[1].Value) ?? ""
);

// Add services to the container.
builder.Services.AddDbContext<ClubRecetasCompartidasContext>(op => op.UseSqlServer(conexion));

builder.Services.AddControllersWithViews();

// Emails (Tools/EmailHelper.cs) y códigos para restablecer la contraseña.
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<EmailHelper>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<CodigoRecuperacionHelper>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
