namespace ClubRecetasCompartidas.Tools
{
    // Nombres de las políticas de límite de peticiones (definidas en Program.cs).
    // Se usan con [EnableRateLimiting(LimitesPeticiones.EnvioCodigos)] en las acciones.
    public static class LimitesPeticiones
    {
        public const string EnvioCodigos = "envio-codigos";
        public const string IntentosCodigo = "intentos-codigo";
        public const string AnalisisIa = "analisis-ia";
    }
}
