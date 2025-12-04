using Flurl.Http;
using MassTransit;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ZOHONexus.WebApi.Helper
{
    public class MassTransitHealthCheck : IHealthCheck
    {
        private readonly IBusControl _busControl;
        private readonly ILogger<MassTransitHealthCheck> _logger;
        private static bool _isInitialized = false;
        private static readonly object _lock = new object();

        public MassTransitHealthCheck(IBusControl busControl,
                                        ILogger<MassTransitHealthCheck> logger)
        {
            _busControl = busControl;
            _logger = logger;
        }

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
                                                                CancellationToken cancellationToken = default)
        {
            try
            {
                ////// Verificar el estado del bus
                ////var busHealth = await Task.Run(() => _busControl.GetProbeResult());

                ////// Convertir los valores del diccionario a IDictionary<string, object> para habilitar LINQ
                ////var results = busHealth.Results.ToDictionary(
                ////    kvp => kvp.Key,
                ////    kvp => kvp.Value as IDictionary<string, object> ?? new Dictionary<string, object>()
                ////);

                ////if (results.Any(r => r.Value.Any(v => v.Key == "status" && v.Value.ToString() == "ready")))
                ////{
                ////    _logger.LogDebug("? MassTransit bus is healthy");
                ////    return HealthCheckResult.Healthy("MassTransit bus is connected and ready");
                ////}
                ////else
                ////{
                ////    _logger.LogWarning("?? MassTransit bus status uncertain");
                ////    return HealthCheckResult.Degraded("MassTransit bus status is uncertain");
                ////}
                ///
                // Verificar si el bus está iniciado
                var busHealth = _busControl.CheckHealth();

                if (busHealth != null && busHealth.Status == BusHealthStatus.Healthy)
                {
                    lock (_lock)
                    {
                        if (!_isInitialized)
                        {
                            _isInitialized = true;
                            _logger.LogInformation("? MassTransit bus is healthy and ready");
                        }
                    }

                    return Task.FromResult(HealthCheckResult.Healthy("MassTransit bus is running"));
                }

                // Si el bus no está saludable pero lleva poco tiempo
                if (!_isInitialized)
                {
                    _logger.LogWarning("?? MassTransit bus still initializing...");
                    return Task.FromResult(HealthCheckResult.Degraded("MassTransit bus is initializing"));
                }

                _logger.LogError("? MassTransit bus is unhealthy");
                return Task.FromResult(HealthCheckResult.Unhealthy("MassTransit bus is not responding"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? MassTransit health check failed");
                return Task.FromResult(HealthCheckResult.Unhealthy("MassTransit bus is not available", ex));
            }
        }
    }
}
