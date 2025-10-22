namespace EduServer_Plataform.Infrastructure.Helpers
{
    public static class ObtenerCodigoRegion
    {
        public static string ObtenerCodigoRegionPorPais(string nombrePais)
        {
            var codigos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Bolivia", "+591" },
                { "Argentina", "+54" },
                { "Peru", "+51" },
                { "Brasil", "+55" },
                { "Chile", "+56" },
                { "Paraguay", "+595" },
                { "Uruguay", "+598" },
                { "México", "+52" },
                { "Colombia", "+57" },
                { "Ecuador", "+593" },
                { "España", "+34" },
                { "Estados Unidos", "+1" },
                { "Venezuela", "+58" }
            };

            return codigos.TryGetValue(nombrePais, out var codigo) ? codigo : "+000";
        }
    }
}
