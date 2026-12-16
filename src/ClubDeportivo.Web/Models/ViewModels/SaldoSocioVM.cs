namespace ClubDeportivo.Web.Models.ViewModels;

// Mapea la vista vw_saldo_socios. Solo lectura: el saldo no se guarda (RN-01).
public class SaldoSocioVM
{
    public int SocioId { get; set; }
    public string Socio { get; set; } = string.Empty;
    public int? CuotasTolerancia { get; set; }
    public int CuotasVencidas { get; set; }
    public bool EnAlerta { get; set; }
    public int? Brecha { get; set; }
}