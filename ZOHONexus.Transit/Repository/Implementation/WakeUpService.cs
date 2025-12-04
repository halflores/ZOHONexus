using Flurl.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using ZOHONexus.Transit.Configuration;
using ZOHONexus.Transit.Repository.Interface;


namespace ZOHONexus.Transit.Repository.Implementation
{
    public class WakeUpService : IWakeUpService
    {
        private readonly ILogger<WakeUpService> _logger;
        private readonly WakeUpOptions _options;
        private readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy;

        public WakeUpService(ILogger<WakeUpService> logger, IOptions<WakeUpOptions> options)
        {
            _logger = logger;
            _options = options.Value;

            // Configurar política de reintento con Polly
            _retryPolicy = Policy
                .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
                .Or<HttpRequestException>()
                .Or<TaskCanceledException>()
                .WaitAndRetryAsync(
                    retryCount: _options.MaxRetries,
                    sleepDurationProvider: retryAttempt => TimeSpan.FromMilliseconds(_options.RetryDelayMs * Math.Pow(2, retryAttempt - 1)), // Exponential backoff
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        _logger.LogWarning("?? Wake-up attempt {RetryCount}/{MaxRetries} failed. Retrying in {Delay}ms",
                            retryCount, _options.MaxRetries, timespan.TotalMilliseconds);
                    });
        }

        public async Task<bool> WakeUpElevenCoreAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("?? Attempting to wake up ElevenCore at {BaseUrl}", _options.ElevenCoreBaseUrl);

                var response = await _retryPolicy.ExecuteAsync(async () =>
                {
                    //var url = $"{_options.ElevenCoreBaseUrl}/api/health/wake";
                    //var request = new FlurlRequest(url)
                    //    .WithTimeout(TimeSpan.FromMilliseconds(_options.TimeoutMs));
                    // Fix: Use ResponseMessage property of IFlurlResponse directly
                    // await request.SendAsync(HttpMethod.Get, null, HttpCompletionOption.ResponseContentRead, cancellationToken);
                    //return flurlResponse.ResponseMessage;

                    var flurlResponse =  await $"{_options.ElevenCoreBaseUrl}/api/health/wake"
                            .WithTimeout(_options.TimeoutMs)
                            .GetAsync(HttpCompletionOption.ResponseContentRead, cancellationToken);

                    return flurlResponse.ResponseMessage;
                });

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("? ElevenCore wake-up successful: {Response}", content);
                    return true;
                }
                else
                {
                    _logger.LogError("? ElevenCore wake-up failed with status: {StatusCode}", response.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Error during ElevenCore wake-up");
                return false;
            }
        }

        public async Task<bool> EnsureElevenCoreReadyAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("?? Checking if ElevenCore is ready...");

                // Primero intentar wake-up
                await WakeUpElevenCoreAsync(cancellationToken);

                // Luego verificar readiness con reintentos
                var readyPolicy = Policy
                    .HandleResult<bool>(isReady => !isReady)
                    .WaitAndRetryAsync(
                        retryCount: _options.ReadinessMaxRetries,
                        sleepDurationProvider: _ => TimeSpan.FromMilliseconds(_options.ReadinessCheckIntervalMs),
                        onRetry: (outcome, timespan, retryCount, context) =>
                        {
                            _logger.LogInformation("? ElevenCore not ready yet. Check {RetryCount}/{MaxRetries}",
                                retryCount, _options.ReadinessMaxRetries);
                        });

                var isReady = await readyPolicy.ExecuteAsync(async () =>
                {
                    try
                    {
                        //var response = await $"{_options.ElevenCoreBaseUrl}/api/health/ready"
                        //    .WithTimeout(_options.TimeoutMs)
                        //    .GetAsync(cancellationToken);

                        var response = await $"{_options.ElevenCoreBaseUrl}/api/health/ready"
                            .WithTimeout(_options.TimeoutMs)
                            .GetAsync(HttpCompletionOption.ResponseContentRead, cancellationToken);

                        //return flurlResponse.ResponseMessage;

                        if (response.ResponseMessage.IsSuccessStatusCode)
                        {
                            _logger.LogDebug("? ElevenCore readiness check passed");
                            return true;
                        }
                        else
                        {
                            _logger.LogDebug("?? ElevenCore not ready yet (Status: {StatusCode})", response.StatusCode);
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogDebug("?? ElevenCore readiness check failed: {Error}", ex.Message);
                        return false;
                    }
                });

                if (isReady)
                {
                    _logger.LogInformation("?? ElevenCore is ready to process messages");
                    return true;
                }
                else
                {
                    _logger.LogWarning("?? ElevenCore is still not ready after {MaxRetries} attempts", _options.ReadinessMaxRetries);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Error ensuring ElevenCore readiness");
                return false;
            }
        }
    }

}
