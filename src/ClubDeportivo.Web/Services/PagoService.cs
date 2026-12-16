using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.DTOs;
using ClubDeportivo.Web.Models.Entidades;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ClubDeportivo.Web.Services;

public class PagoService
{
    private readonly ClubDbContext _db;
    public PagoService(ClubDbContext db) => _db = db;

    // H3: registrar pago y rechazar pago duplicado
    public async Task<ResultadoOperacion> RegistrarAsync(PagoCrearDto dto)
    {
        // RN-03: monto > 0 y fecha válida
        if (dto.CuotaId is null)
            return ResultadoOperacion.Rechazo("Debe seleccionar una cuota.");
        if (dto.Monto is null || dto.Monto <= 0)
            return ResultadoOperacion.Rechazo("El monto del pago debe ser mayor que cero.");
        if (dto.FechaPago is null || dto.FechaPago.Value == DateOnly.MinValue
            || dto.FechaPago.Value.Year < 2000 || dto.FechaPago.Value.Year > 2100)
            return ResultadoOperacion.Rechazo("La fecha de pago no es válida.");

        var cuota = await _db.Cuotas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == dto.CuotaId);
        if (cuota is null)
            return ResultadoOperacion.Rechazo("La cuota no existe.");

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // RN-02: si ya tiene pago, se rechaza y no se modifica nada
            if (await _db.Pagos.AnyAsync(p => p.CuotaId == dto.CuotaId))
            {
                await tx.RollbackAsync();
                return ResultadoOperacion.Rechazo("La cuota ya fue pagada.");
            }

            _db.Pagos.Add(new Pago
            {
                CuotaId = dto.CuotaId.Value,
                FechaPago = dto.FechaPago.Value,
                Monto = dto.Monto.Value
            });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return ResultadoOperacion.Ok($"Pago de la cuota {cuota.Periodo} registrado correctamente.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Respaldo ante concurrencia: UNIQUE(cuota_id) en la BD (SQLSTATE 23505)
            await tx.RollbackAsync();
            return ResultadoOperacion.Rechazo("La cuota ya fue pagada.");
        }
    }
}