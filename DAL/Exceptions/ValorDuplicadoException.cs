using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DAL.Exceptions
{
    // Se lanza al intentar guardar un valor que ya existe en una columna con índice único
    // (nombre de ingrediente, NickName de usuario...).
    public class ValorDuplicadoException : Exception
    {
        public ValorDuplicadoException(string mensaje, Exception? inner = null)
            : base(mensaje, inner) { }

        // 2601: fila duplicada en índice único. 2627: violación de restricción UNIQUE / PK.
        public static bool EsClaveDuplicada(DbUpdateException ex)
            => ex.InnerException is SqlException { Number: 2601 or 2627 };
    }
}
