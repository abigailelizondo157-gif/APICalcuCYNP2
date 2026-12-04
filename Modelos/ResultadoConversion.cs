using System.ComponentModel.DataAnnotations;

namespace APICalcu.Modelos
{
    public class ResultadoConversion
    {
       
        public string Tipo_Operacion { get; init; } = string.Empty;

        public string Valor_Entrada { get; init; } = string.Empty;

        public string Valor_Salida { get; init; } = string.Empty;

        public int? Id_Historial { get; init; }
    }
}
