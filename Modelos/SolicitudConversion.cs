using System.ComponentModel.DataAnnotations;

namespace APICalcu.Modelos
{
    public sealed class SolicitudConversion
    {
        [Required(ErrorMessage = "Ingrese el valor que desea convertir.")]
        [RegularExpression(@"[0-9A-Fa-f]{1,64}",
        ErrorMessage = "Ingrese de 1 a 64 caracteres entre 0–9 y A–F.")]
        public string Valor { get; init; } = string.Empty;

        public string? Usuario { get; init; }

        public Boolean Registar_Historial { get; init; } = true;
    }
}
