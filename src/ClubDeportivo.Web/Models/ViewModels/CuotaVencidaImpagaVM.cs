namespace ClubDeportivo.Web.Models.ViewModels;

// Mapea la vista vw_cuotas_vencidas_impagas
public class CuotaVencidaImpagaVM
{
    public int CuotaId { get; set; }
    public int SocioId { get; set; }
    public string Socio { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public DateOnly Vencimiento { get; set; }
    public decimal Monto { get; set; }
}