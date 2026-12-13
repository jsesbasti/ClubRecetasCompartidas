using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace ClubRecetasCompartidas.Tools
{
    // Códigos de 6 dígitos para restablecer la contraseña.
    // Se guardan en memoria (no en la BD), así que se pierden si se reinicia la aplicación:
    // el usuario solo tendría que pedir otro.
    public class CodigoRecuperacionHelper
    {
        public const int MinutosValidez = 15;
        private const int IntentosMaximos = 5;

        private readonly IMemoryCache _cache;

        public CodigoRecuperacionHelper(IMemoryCache cache)
        {
            _cache = cache;
        }

        private sealed class Entrada
        {
            public required byte[] HashCodigo { get; init; }
            public int Intentos { get; set; }
        }

        // Genera un código nuevo para ese usuario (invalida el anterior) y lo devuelve para enviarlo por email.
        public string Generar(int idUsuario)
        {
            var codigo = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            _cache.Set(Clave(idUsuario), new Entrada { HashCodigo = Hash(codigo) },
                TimeSpan.FromMinutes(MinutosValidez));
            return codigo;
        }

        // Comprueba el código. Si es correcto se consume (no se puede reutilizar).
        // Tras demasiados intentos fallidos el código se anula y hay que pedir otro.
        public bool Validar(int idUsuario, string codigo)
        {
            var clave = Clave(idUsuario);
            if (!_cache.TryGetValue(clave, out Entrada? entrada) || entrada == null)
                return false;

            lock (entrada)
            {
                if (entrada.Intentos >= IntentosMaximos)
                    return false;

                if (CryptographicOperations.FixedTimeEquals(entrada.HashCodigo, Hash(codigo ?? "")))
                {
                    entrada.Intentos = IntentosMaximos; // impide reutilizarlo en peticiones simultáneas
                    _cache.Remove(clave);
                    return true;
                }

                entrada.Intentos++;
                if (entrada.Intentos >= IntentosMaximos)
                    _cache.Remove(clave);
                return false;
            }
        }

        private static string Clave(int idUsuario) => $"reset-password:{idUsuario}";

        private static byte[] Hash(string codigo) => SHA256.HashData(Encoding.UTF8.GetBytes(codigo));
    }
}
