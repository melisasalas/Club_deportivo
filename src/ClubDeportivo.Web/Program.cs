using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("ClubDeportivo");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("No se encontro la cadena de conexion 'ClubDeportivo'.");
}

builder.Services.AddDbContext<ClubDbContext>(options => options.UseNpgsql(connectionString));

// Servicios de negocio
builder.Services.AddScoped<SocioService>();
builder.Services.AddScoped<CuotaService>();
builder.Services.AddScoped<PagoService>();
builder.Services.AddScoped<CobroService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Cultura fija: los decimales se envian con punto (100.50) desde los formularios.
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US")
    .AddSupportedUICultures("en-US"));

app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapGet("/diagnostico-db", async (ClubDbContext db) =>
{
    try
    {
        bool conectado = await db.Database.CanConnectAsync();
        return conectado
            ? Results.Ok("CONEXION EXITOSA CON POSTGRESQL")
            : Results.Problem("No se pudo conectar con PostgreSQL.");
    }
    catch (Exception ex)
    {
        return Results.Problem(title: "Error de conexion", detail: ex.Message);
    }
});

app.Run();