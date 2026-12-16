using System.Text.RegularExpressions;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.DTOs;
using ClubDeportivo.Web.Models.Entidades;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ClubDeportivo.Web.Services;

public class CuotaService
{
    private static readonly Regex PeriodoRegex = new(@"^[0-9]{4}-(0[1-9]|1[0-2])$");
    private readonly ClubDbContext _db;
    public CuotaService(ClubDbContext db) => _db = db;

    private IQueryable<CuotaListaVM> ConsultaLista() =>
        _db.Cuotas.AsNoTracking()
            .OrderBy(c => c.Socio!.Nombre).ThenBy(c => c.Periodo)
            .Select(c => new CuotaListaVM
            {
                Id = c.Id,
                Socio = c.Socio!.Nombre,
                Periodo = c.Periodo,
                Vencimiento = c.FechaVencimiento,
                Monto = c.Monto,
                Pagada = c.Pago != null
            });

    public Task<List<CuotaListaVM>> ListarAsync() => ConsultaLista().ToListAsync();

    // Cuotas que todavía no tienen pago (para el formulario de pagos)
    public Task<List<CuotaListaVM>> ListarSinPagoAsync() =>
        ConsultaLista().Where(c => !c.Pagada).ToListAsync();

    // H2: registrar cuota emitida
    public async Task<ResultadoOperacion> RegistrarAsync(CuotaCrearDto dto)
    {
        if (dto.SocioId is null)
            return ResultadoOperacion.Rechazo("Debe seleccionar un socio.");

        var periodo = (dto.Periodo ?? string.Empty).Trim();
        if (!PeriodoRegex.IsMatch(periodo))
            return ResultadoOperacion.Rechazo("El período debe tener el formato AAAA-MM (ej. 2026-11).");

        // RN-03: fechas válidas y montos mayores a cero
        if (dto.Vencimiento is null || dto.Vencimiento.Value == DateOnly.MinValue
            || dto.Vencimiento.Value.Year < 2000 || dto.Vencimiento.Value.Year > 2100)
            return ResultadoOperacion.Rechazo("La fecha de vencimiento no es válida.");

        if (dto.Monto is null || dto.Monto <= 0)
            return ResultadoOperacion.Rechazo("El monto debe ser mayor que cero.");

        if (!await _db.Socios.AnyAsync(s => s.Id == dto.SocioId))
            return ResultadoOperacion.Rechazo("El socio seleccionado no existe.");

        if (await _db.Cuotas.AnyAsync(c => c.SocioId == dto.SocioId && c.Periodo == periodo))
            return ResultadoOperacion.Rechazo($"El socio ya tiene una cuota para el período {periodo}.");

        try
        {
            _db.Cuotas.Add(new Cuota
            {
                SocioId = dto.SocioId.Value,
                Periodo = periodo,
                FechaVencimiento = dto.Vencimiento.Value,
                Monto = dto.Monto.Value
            });
            await _db.SaveChangesAsync();
            return ResultadoOperacion.Ok($"Cuota {periodo} registrada correctamente.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return ResultadoOperacion.Rechazo($"El socio ya tiene una cuota para el período {periodo}.");
        }
    }
}