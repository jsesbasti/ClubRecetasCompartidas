using System.Text.RegularExpressions;
using System.Threading.RateLimiting;
using ClubRecetasCompartidas.Dal.Data;
using ClubRecetasCompartidas.Tools;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var conexionPlantilla = builder.Configuration.GetConnectionString("Club")
    ?? throw new InvalidOperationException("Falta cadena de conexión");

// .NET no expande los ${VARIABLE} de appsettings.json: se sustituyen aquí por valores de la configuración
// (user-secrets en desarrollo, variables de entorno en producción).
var conexion = Regex.Replace(conexionPlantilla, @"\$\{(\w+)\}", m =>
    builder.Configuration[m.Groups[1].Value] ?? ""
);

// Add services to the container.
builder.Services.AddDbContext<ClubRecetasCompartidasContext>(op => op.UseSqlServer(conexion));

builder.Services.AddControllersWithViews();

// Emails (Tools/EmailHelper.cs) y códigos para restablecer la contraseña.
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<EmailHelper>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<CodigoVerificacionHelper>();

// Análisis de recetas con IA (Tools/ModeracionIaHelper.cs, API de Google Gemini).
builder.Services.Configure<GeminiSettings>(builder.Configuration.GetSection("Gemini"));
builder.Services.AddHttpClient<ModeracionIaHelper>((sp, http) =>
{
    var gemini = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<GeminiSettings>>().Value;
    http.BaseAddress = new Uri(gemini.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(60);
    http.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", gemini.ApiKey);
});

// Límite de peticiones por IP en las acciones que envían o comprueban códigos.
// Complementa los límites por usuario de CodigoVerificacionHelper: estos frenan a quien
// prueba con muchos usuarios distintos desde la misma máquina.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "Has hecho demasiadas peticiones. Espera unos minutos y vuelve a intentarlo.",
            token
        );
    };

    // Acciones que envían un email con código.
    options.AddPolicy(
        LimitesPeticiones.EnvioCodigos,
        http => RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(15),
            }
        )
    );

    // Análisis con IA: cada petición consume cupo de la API.
    options.AddPolicy(
        LimitesPeticiones.AnalisisIa,
        http => RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(15),
            }
        )
    );

    // Acciones donde se escribe un código (evita probar códigos a lo bruto).
    options.AddPolicy(
        LimitesPeticiones.IntentosCodigo,
        http => RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(15),
            }
        )
    );
});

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
app.UseRateLimiter();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
