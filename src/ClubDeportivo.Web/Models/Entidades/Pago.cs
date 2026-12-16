namespace ClubDeportivo.Web.Models.Entidades;

public class Pago
{
    public int Id { get; set; }
    public int CuotaId { get; set; }
    public DateOnly FechaPago { get; set; }
    public decimal Monto { get; set; }
    public Cuota? Cuota { get; set; }
}