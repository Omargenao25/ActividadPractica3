namespace ActividadPractica3.ContraseñaSegura
{
    public class ApiKeyContraseñaSegura
    {
        private readonly RequestDelegate _next;
        private const string APIKEYNAME = "X-API-Key";
        private const string APIKEYVALUE = "OmarContraseñaSegura25";

        public ApiKeyContraseñaSegura(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
           
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(APIKEYNAME, out var extractedApiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized. Falta la cabecera X-API-Key.");
                return;
            }

            if (!APIKEYVALUE.Equals(extractedApiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized. Clave API invalida.");
                return;
            }

            await _next(context);
        }
    }
}
