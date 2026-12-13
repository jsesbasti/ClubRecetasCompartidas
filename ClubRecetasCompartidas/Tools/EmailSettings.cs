namespace ClubRecetasCompartidas.Tools
{
    // Configuración SMTP. Se lee de la sección "Email" de appsettings.json.
    // Usuario y Clave NO van en appsettings: se guardan con user-secrets
    // (dotnet user-secrets set "Email:Usuario" "...") o variables de entorno (Email__Usuario).
    public class EmailSettings
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string Usuario { get; set; } = "";
        public string Clave { get; set; } = "";

        // Dirección que aparece como remitente (p. ej. cuenta+mailer@gmail.com).
        // Si se deja vacía se usa Usuario. Usuario debe ser la cuenta real dueña de la clave de aplicación.
        public string Remitente { get; set; } = "";
        public string NombreRemitente { get; set; } = "Club de Recetas Compartidas";
    }
}
