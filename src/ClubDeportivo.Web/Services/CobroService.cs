using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Services;

// Solo lee vistas SQL: el saldo se deriva, nunca se guarda ni se edita (RN-01)
public class CobroService
{
    private readonly ClubDbContext _db;
    public CobroService(ClubDbContext db) => _db = db;

    // H4: saldo (cuotas vencidas impagas) por socio. 0 si no tiene.
    public Task<List<SaldoSocioVM>> ObtenerSaldoSociosAsync() =>
        _db.SaldoSocios.AsNoTracking().OrderBy(s => s.Socio).ToListAsync();

    // Detalle de las cuotas vencidas impagas
    public Task<List<CuotaVencidaImpagaVM>> ObtenerCuotasVencidasImpagasAsync() =>
        _db.CuotasVencidasImpagas.AsNoTracking()
            .OrderBy(c => c.Socio).ThenBy(c => c.Periodo).ToListAsync();
}