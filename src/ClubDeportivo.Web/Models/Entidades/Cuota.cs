namespace ClubDeportivo.Web.Models.Entidades;

public class Cuota
{
    public int Id { get; set; }
    public int SocioId { get; set; }
    public string Periodo { get; set; } = string.Empty;   // AAAA-MM
    public DateOnly FechaVencimiento { get; set; }
    public decimal Monto { get; set; }
    public Socio? Socio { get; set; }
    public Pago? Pago { get; set; }
}