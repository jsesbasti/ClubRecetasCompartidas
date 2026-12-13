using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace ClubRecetasCompartidas.Tools
{
    // Para qué sirve cada código. Un código de un tipo no vale para otro.
    public enum TipoCodigo
    {
        RecuperarPassword,
        VerificarEmail,
        CambiarEmail,
    }

    // Códigos de 6 dígitos que se envían por email (recuperar contraseña, verificar email, cambiar email).
    // Se guardan en memoria (no en la BD), así que se pierden si se reinicia la aplicación:
    // el usuario solo tendría que pedir otro.
    //
    // Límites por usuario y tipo de código, para que nadie pueda llenar el buzón de otro
    // ni gastar el cupo de envíos de la cuenta de Gmail:
    //   - Hay que esperar SegundosEntreEnvios entre un código y el siguiente.
    //   - Como mucho EnviosMaximosPorHora códigos en una hora.
    public class CodigoVerificacionHelper
    {
        public const int MinutosValidez = 15;
        public const int SegundosEntreEnvios = 60;
        public const int EnviosMaximosPorHora = 5;
        private const int IntentosMaximos = 5;

        private readonly IMemoryCache _cache;
        private readonly object _lock = new();

        public CodigoVerificacionHelper(IMemoryCache cache)
        {
            _cache = cache;
        }

        private sealed class Entrada
        {
            public required byte[] HashCodigo { get; init; }
            public string? Dato { get; init; }
            public int Intentos { get; set; }
        }

        // Generar(...) devuelve el código, o null si se ha superado un límite.
        // En ese caso "espera" indica cuánto falta para poder pedir otro.
        //
        // "dato" guarda información ligada al código; por ejemplo, el email nuevo en un cambio de email.
        // Se recupera al validar, así no hay que fiarse de lo que mande el formulario.
        public string? Generar(TipoCodigo tipo, int idUsuario, out TimeSpan espera, string? dato = null)
        {
            var ahora = DateTimeOffset.UtcNow;
            var claveEnvios = $"codigo-envios:{tipo}:{idUsuario}";

            lock (_lock)
            {
                var envios = _cache.Get<List<DateTimeOffset>>(claveEnvios) ?? new List<DateTimeOffset>();
                envios.RemoveAll(e => ahora - e > TimeSpan.FromHours(1));

                if (envios.Count > 0)
                {
                    var desdeUltimo = ahora - envios[^1];
                    if (desdeUltimo < TimeSpan.FromSeconds(SegundosEntreEnvios))
                    {
                        espera = TimeSpan.FromSeconds(SegundosEntreEnvios) - desdeUltimo;
                        return null;
                    }
                }

                if (envios.Count >= EnviosMaximosPorHora)
                {
                    espera = envios[0].AddHours(1) - ahora;
                    return null;
                }

                envios.Add(ahora);
                _cache.Set(claveEnvios, envios, TimeSpan.FromHours(1));

                var codigo = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
                // Un código nuevo sustituye al anterior del mismo tipo.
                _cache.Set(
                    ClaveCodigo(tipo, idUsuario),
                    new Entrada { HashCodigo = Hash(codigo), Dato = dato },
                    TimeSpan.FromMinutes(MinutosValidez)
                );

                espera = TimeSpan.Zero;
                return codigo;
            }
        }

        // Comprueba el código. Si es correcto se consume (no se puede reutilizar) y devuelve el "dato" guardado.
        // Tras demasiados intentos fallidos el código se anula y hay que pedir otro.
        public bool Validar(TipoCodigo tipo, int idUsuario, string codigo, out string? dato)
        {
            dato = null;
            var clave = ClaveCodigo(tipo, idUsuario);

            lock (_lock)
            {
                if (!_cache.TryGetValue(clave, out Entrada? entrada) || entrada == null)
                    return false;

                if (CryptographicOperations.FixedTimeEquals(entrada.HashCodigo, Hash(codigo ?? "")))
                {
                    _cache.Remove(clave);
                    dato = entrada.Dato;
                    return true;
                }

                entrada.Intentos++;
                if (entrada.Intentos >= IntentosMaximos)
                    _cache.Remove(clave);
                return false;
            }
        }

        // Texto para mostrar al usuario cuando ha superado un límite.
        public static string MensajeEspera(TimeSpan espera)
        {
            var segundos = (int)Math.Ceiling(espera.TotalSeconds);
            return segundos <= 90
                ? $"Espera {segundos} segundos antes de pedir otro código."
                : $"Has pedido demasiados códigos. Inténtalo de nuevo en {(int)Math.Ceiling(espera.TotalMinutes)} minutos.";
        }

        private static string ClaveCodigo(TipoCodigo tipo, int idUsuario) => $"codigo:{tipo}:{idUsuario}";

        private static byte[] Hash(string codigo) => SHA256.HashData(Encoding.UTF8.GetBytes(codigo));
    }
}
