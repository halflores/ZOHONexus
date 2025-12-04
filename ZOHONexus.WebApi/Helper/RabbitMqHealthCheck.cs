using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using ZOHONexus.Transit.Configuration;

namespace ZOHONexus.WebApi.Helper
{
    public class RabbitMqHealthCheck : IHealthCheck
    {
        private readonly ILogger<RabbitMqHealthCheck> _logger;
        private readonly RabbitMQOptions _rabbitMQOptions;
        public RabbitMqHealthCheck(IOptions<RabbitMQOptions> rabbitMQOptions, ILogger<RabbitMqHealthCheck> logger)
        {
            _rabbitMQOptions = rabbitMQOptions.Value;
            _logger = logger;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var factory = new RabbitMQ.Client.ConnectionFactory()
                {
                    HostName = _rabbitMQOptions.Host,
                    Port = _rabbitMQOptions.Port,
                    UserName = _rabbitMQOptions.User,
                    Password = _rabbitMQOptions.Password,
                    VirtualHost = _rabbitMQOptions.VirtualHost,
                    RequestedHeartbeat = TimeSpan.FromSeconds(10),
                    NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
                };

                var connection = await Task.Run(() => factory.CreateConnectionAsync(), cancellationToken);

                if (connection.IsOpen)
                {
                    _logger.LogDebug("? RabbitMQ connection is healthy");
                    return HealthCheckResult.Healthy("RabbitMQ is accessible");
                }
                else
                {
                    _logger.LogWarning("?? RabbitMQ channel is not open");
                    return HealthCheckResult.Degraded("RabbitMQ channel is not open");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? RabbitMQ health check failed");
                return HealthCheckResult.Unhealthy("RabbitMQ is not accessible", ex);
            }
        }

    }
}
