namespace ClubDeportivo.Web.Models.Entidades;

public class Socio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? CuotasTolerancia { get; set; }   // NULL = sin umbral (RN-05)
    public ICollection<Cuota> Cuotas { get; set; } = new List<Cuota>();
}