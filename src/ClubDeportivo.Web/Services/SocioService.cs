using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.DTOs;
using ClubDeportivo.Web.Models.Entidades;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ClubDeportivo.Web.Services;

public class SocioService
{
    private readonly ClubDbContext _db;
    public SocioService(ClubDbContext db) => _db = db;

    public Task<List<Socio>> ListarAsync() =>
        _db.Socios.AsNoTracking().OrderBy(s => s.Nombre).ToListAsync();

    // H1: registrar socio con nombre único
    public async Task<ResultadoOperacion> RegistrarAsync(SocioCrearDto dto)
    {
        var nombre = (dto.Nombre ?? string.Empty).Trim();

        if (nombre.Length == 0)
            return ResultadoOperacion.Rechazo("El nombre del socio es obligatorio.");
        if (nombre.Length > 120)
            return ResultadoOperacion.Rechazo("El nombre no puede superar 120 caracteres.");

        // Duplicado (sin distinguir mayúsculas/minúsculas)
        bool existe = await _db.Socios.AnyAsync(s => s.Nombre.ToLower() == nombre.ToLower());
        if (existe)
            return ResultadoOperacion.Rechazo($"Ya existe un socio llamado '{nombre}'.");

        try
        {
            _db.Socios.Add(new Socio { Nombre = nombre });
            await _db.SaveChangesAsync();
            return ResultadoOperacion.Ok($"Socio '{nombre}' registrado correctamente.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Respaldo: la restricción UNIQUE de la BD detectó un duplicado
            return ResultadoOperacion.Rechazo($"Ya existe un socio llamado '{nombre}'.");
        }
    }
}