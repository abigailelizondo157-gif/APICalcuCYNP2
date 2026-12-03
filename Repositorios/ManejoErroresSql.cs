using Microsoft.Data.SqlClient;

namespace APICalcu.Repositorios
{
    public class ManejoErroresSql
    {
        public const int ErrorValidacion = 50001;

        public const int ErrorNoEncontrado = 50004;

        public static bool EsErrorDeNegocio(SqlException excepcion, out Exception excepcionTraducida)
        {
            switch (excepcion.Number)
            {
                case ErrorValidacion:
                    excepcionTraducida = new ArgumentException(excepcion.Message, excepcion);
                    return true;

                case ErrorNoEncontrado:
                    excepcionTraducida = new KeyNotFoundException(excepcion.Message, excepcion);
                    return true;

                default:
                    excepcionTraducida = excepcion;
                    return false;
            }
        }
    }
}
