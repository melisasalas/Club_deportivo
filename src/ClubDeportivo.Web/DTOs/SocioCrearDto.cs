using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.DTOs;

public class SocioCrearDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}