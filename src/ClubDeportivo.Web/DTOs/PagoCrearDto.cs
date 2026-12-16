using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.DTOs;

public class PagoCrearDto
{
    [Required(ErrorMessage = "Seleccione una cuota.")]
    public int? CuotaId { get; set; }

    [Required(ErrorMessage = "La fecha de pago es obligatoria.")]
    [DataType(DataType.Date)]
    public DateOnly? FechaPago { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El monto debe ser mayor que cero.")]
    public decimal? Monto { get; set; }
}