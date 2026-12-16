namespace ClubDeportivo.Web.Models.ViewModels;

public class CuotaListaVM
{
    public int Id { get; set; }
    public string Socio { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public DateOnly Vencimiento { get; set; }
    public decimal Monto { get; set; }
    public bool Pagada { get; set; }
}