using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    internal class Configuracion
    {
        public static string Cadena =
            @$"Server={Environment.GetEnvironmentVariable("SERVIDOR_SQL") ?? ""};" +
            $"Database={Environment.GetEnvironmentVariable("DATABASE_NOMBRE") ?? ""};" +
            $"User ID={Environment.GetEnvironmentVariable("USUARIO_SQL") ?? ""};" +
            $"Password={Environment.GetEnvironmentVariable("CLAVE_SQL") ?? ""};" +
            "Encrypt=True;TrustServerCertificate=True;";
    }
}
