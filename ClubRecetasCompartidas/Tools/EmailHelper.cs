using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ClubRecetasCompartidas.Tools
{
    // Envío de emails por SMTP (Gmail) con MailKit.
    // Se registra en Program.cs y se recibe por constructor en los controladores.
    // Ningún método lanza excepciones: si el envío falla se registra en el log y devuelve false,
    // para que un problema con el correo no rompa el registro, la publicación de recetas, etc.
    public class EmailHelper
    {
        private readonly EmailSettings _config;
        private readonly ILogger<EmailHelper> _logger;

        public EmailHelper(IOptions<EmailSettings> config, ILogger<EmailHelper> logger)
        {
            _config = config.Value;
            _logger = logger;
        }

        // Envío genérico: lo usan todas las demás funciones.
        public async Task<bool> EnviarEmailAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            if (string.IsNullOrWhiteSpace(_config.Usuario) || string.IsNullOrWhiteSpace(_config.Clave))
            {
                _logger.LogWarning("Email no configurado (falta Email:Usuario o Email:Clave). No se envía '{Asunto}'.", asunto);
                return false;
            }

            try
            {
                var mensaje = new MimeMessage();
                var remitente = string.IsNullOrWhiteSpace(_config.Remitente) ? _config.Usuario : _config.Remitente;
                mensaje.From.Add(new MailboxAddress(_config.NombreRemitente, remitente));
                mensaje.To.Add(MailboxAddress.Parse(destinatario));
                mensaje.Subject = asunto;
                mensaje.Body = new BodyBuilder { HtmlBody = Plantilla(asunto, cuerpoHtml) }.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_config.Host, _config.Port, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config.Usuario, _config.Clave);
                await smtp.SendAsync(new MailKit.SendRequest(mensaje)); // MailKit 5: se envía un SendRequest
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar el email '{Asunto}'.", asunto);
                return false;
            }
        }

        public Task<bool> EnviarBienvenidaAsync(string email, string nickName)
        {
            var cuerpo = $"""
                <p>¡Hola, <strong>{H(nickName)}</strong>!</p>
                <p>Tu cuenta en el Club de Recetas Compartidas se ha creado correctamente.</p>
                <p>Ya puedes compartir tus recetas y guardar tus favoritas.</p>
                """;
            return EnviarEmailAsync(email, "Bienvenido al Club de Recetas Compartidas", cuerpo);
        }

        // Se avisa a la dirección antigua (por si el cambio no lo hizo el titular) y a la nueva.
        public async Task<bool> EnviarCambioEmailAsync(string emailAnterior, string emailNuevo, string nickName)
        {
            var aviso = $"""
                <p>Hola, <strong>{H(nickName)}</strong>:</p>
                <p>El email de tu cuenta se ha cambiado a <strong>{H(emailNuevo)}</strong>.</p>
                <p>Si no has sido tú, ponte en contacto con un administrador.</p>
                """;
            var confirmacion = $"""
                <p>Hola, <strong>{H(nickName)}</strong>:</p>
                <p>A partir de ahora recibirás en esta dirección los avisos del Club de Recetas Compartidas.</p>
                """;

            var okAnterior = await EnviarEmailAsync(emailAnterior, "Se ha cambiado el email de tu cuenta", aviso);
            var okNuevo = await EnviarEmailAsync(emailNuevo, "Email actualizado", confirmacion);
            return okAnterior && okNuevo;
        }

        public Task<bool> EnviarRecetaAceptadaAsync(string email, string nickName, string nombreReceta)
        {
            var cuerpo = $"""
                <p>Hola, <strong>{H(nickName)}</strong>:</p>
                <p>Tu receta <strong>{H(nombreReceta)}</strong> ha sido revisada y ya está publicada.</p>
                <p>¡Gracias por compartirla!</p>
                """;
            return EnviarEmailAsync(email, "Tu receta ha sido publicada", cuerpo);
        }

        public Task<bool> EnviarRecetaRechazadaAsync(string email, string nickName, string nombreReceta, string? motivo = null)
        {
            var textoMotivo = string.IsNullOrWhiteSpace(motivo)
                ? ""
                : $"<p><strong>Motivo:</strong> {H(motivo)}</p>";
            var cuerpo = $"""
                <p>Hola, <strong>{H(nickName)}</strong>:</p>
                <p>Tu receta <strong>{H(nombreReceta)}</strong> no ha sido aceptada.</p>
                {textoMotivo}
                <p>Puedes modificarla y volver a enviarla.</p>
                """;
            return EnviarEmailAsync(email, "Tu receta no ha sido aceptada", cuerpo);
        }

        public Task<bool> EnviarCodigoRecuperacionAsync(string email, string nickName, string codigo, int minutosValidez)
        {
            var cuerpo = $"""
                <p>Hola, <strong>{H(nickName)}</strong>:</p>
                <p>Has pedido restablecer tu contraseña. Tu código es:</p>
                <p style="font-size:28px;font-weight:bold;letter-spacing:6px;">{H(codigo)}</p>
                <p>Caduca en {minutosValidez} minutos. Si no lo has pedido tú, ignora este email.</p>
                """;
            return EnviarEmailAsync(email, "Código para restablecer tu contraseña", cuerpo);
        }

        // Escapa los datos del usuario para que no se interpreten como HTML.
        private static string H(string texto) => WebUtility.HtmlEncode(texto);

        private static string Plantilla(string titulo, string contenido) => $"""
            <div style="font-family:Arial,sans-serif;max-width:560px;margin:auto;color:#222;">
              <h2 style="color:#c0392b;">{H(titulo)}</h2>
              {contenido}
              <hr style="border:none;border-top:1px solid #ddd;margin-top:24px;">
              <p style="font-size:12px;color:#888;">Club de Recetas Compartidas</p>
            </div>
            """;
    }
}
