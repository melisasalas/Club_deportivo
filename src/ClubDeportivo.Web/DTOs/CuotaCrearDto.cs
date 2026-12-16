using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.DTOs;

public class CuotaCrearDto
{
    [Required(ErrorMessage = "Seleccione un socio.")]
    public int? SocioId { get; set; }

    [Required(ErrorMessage = "El período es obligatorio.")]
    [RegularExpression(@"^[0-9]{4}-(0[1-9]|1[0-2])$",
        ErrorMessage = "El período debe tener el formato AAAA-MM (ej. 2026-11).")]
    public string Periodo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    [DataType(DataType.Date)]
    public DateOnly? Vencimiento { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El monto debe ser mayor que cero.")]
    public decimal? Monto { get; set; }
}