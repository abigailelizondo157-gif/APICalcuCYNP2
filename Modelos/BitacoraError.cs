namespace APICalcu.Modelos
{
    public class BitacoraError
    {
        public int Id { get; set; }
        public string Origen { get; set; } = string.Empty;
        public int? Numero_Error { get; set; }
        public int? Severidad { get; set; }
        public int? Estado { get; set; }
        public int? Linea { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha_Creacion { get; set; }
        public string? Usuario_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public string? Usuario_Modificacion { get; set; }
    }
}
}
