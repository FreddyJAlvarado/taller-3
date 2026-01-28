namespace ApiGateway.Handlers
{
    /// <summary>
    /// Handler que agrega el header secreto a todas las peticiones que van hacia los microservicios
    /// </summary>
    public class GatewaySecretHandler : DelegatingHandler
    {
        private readonly IConfiguration _configuration;

        public GatewaySecretHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, 
            CancellationToken cancellationToken)
        {
            // Agregar el header secreto a la petición
            var secret = _configuration["GatewaySecret"] ?? "mi-secreto-super-seguro-12345";
            request.Headers.Add("X-Gateway-Secret", secret);
            
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
