namespace ClubDeportivo.Web.Services;

// Resultado uniforme de una operación: éxito o rechazo con mensaje claro (RN-02)
public record ResultadoOperacion(bool Exito, string Mensaje)
{
    public static ResultadoOperacion Ok(string mensaje) => new(true, mensaje);
    public static ResultadoOperacion Rechazo(string mensaje) => new(false, mensaje);
}   