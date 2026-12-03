namespace APICalcu.Modelos
{
    public sealed class HistorialConversiones
    {
        public int Id { get; init; }
        public string Tipo_Operacion { get; init; } = string.Empty;
        public string Valor_Entrada { get; init; } = string.Empty;
        public string Valor_Salida { get; init; } = string.Empty;
        public DateTime Fecha_Registro { get; init; }
        public DateTime Fecha_Creacion { get; init; }
        public string Usuario_Creacion { get; init; } = string.Empty;
        public DateTime? Fecha_Modificacion { get; init; }
        public string? Usuario_Modificacion { get; init; }
    }
}
