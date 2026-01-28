using Consul;
using Microsoft.AspNetCore.Http;
using Ocelot.Logging;
using Ocelot.Provider.Consul;
using Ocelot.Provider.Consul.Interfaces;
using Ocelot.Values;

namespace ApiGateway.Services
{
    /// <summary>
    /// Custom Consul Service Builder que usa ServiceAddress en lugar del Node Address
    /// </summary>
    public class MyConsulServiceBuilder : DefaultConsulServiceBuilder
    {
        public MyConsulServiceBuilder(
            IHttpContextAccessor contextAccessor,
            IConsulClientFactory clientFactory,
            IOcelotLoggerFactory loggerFactory)
            : base(contextAccessor, clientFactory, loggerFactory)
        {
        }

        /// <summary>
        /// Override para usar ServiceAddress cuando está disponible
        /// </summary>
        protected override string GetDownstreamHost(ServiceEntry entry, Node node)
        {
            // Si el servicio tiene una dirección definida, usarla
            if (!string.IsNullOrEmpty(entry.Service.Address))
            {
                return entry.Service.Address;
            }

            // Sino, usar el comportamiento por defecto
            return base.GetDownstreamHost(entry, node);
        }
    }
}
