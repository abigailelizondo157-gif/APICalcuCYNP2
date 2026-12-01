using System.ComponentModel.DataAnnotations;

namespace APICalcu.Modelos
{
    public sealed class Historial
    {
        [Required]
        [StringLength(100)]
        public string TipoOperacion { get; init; } = string.Empty;

        [Required]
        [StringLength(64)]
        public string ValorEntrada { get; init; } = string.Empty;

        [Required]
        [StringLength(64)]
        public string ValorSalida { get; init; } = string.Empty;
    }
}
