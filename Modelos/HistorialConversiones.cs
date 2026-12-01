namespace APICalcu.Modelos
{
    public sealed class HistorialConversiones
    {
        public int Identificador { get; init; }
        public string TipoOperacion { get; init; } = string.Empty;
        public string ValorEntrada { get; init; } = string.Empty;
        public string ValorSalida { get; init; } = string.Empty;
        public DateTime FechaCreacion { get; init; }
        public string UsuarioCreacion { get; init; } = string.Empty;
        public DateTime? FechaModificacion { get; init; }
        public string? UsuarioModificacion { get; init; }
    }
}
