namespace ClubRecetasCompartidas.Tools
{
    // Configuración de la API de Google Gemini. Se lee de la sección "Gemini" de appsettings.json.
    // ApiKey NO va en appsettings: se guarda con user-secrets
    // (dotnet user-secrets set "Gemini:ApiKey" "...") o variable de entorno (Gemini__ApiKey).
    public class GeminiSettings
    {
        public string ApiKey { get; set; } = "";

        // Endpoint de Gemini compatible con el formato de OpenAI (chat/completions).
        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/openai/";

        // Nombre del modelo tal y como aparece en Google AI Studio.
        public string Modelo { get; set; } = "gemini-3.5-flash-lite";
    }
}
