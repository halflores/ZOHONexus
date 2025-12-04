using Flurl.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZOHONexus.Infraestructure.Entity;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;

namespace ZOHONexus.Infraestructure.Repository.Implementation
{
    public class ZohoAuthenticateHandler : IZohoAuthenticateHandler
    {
        private string _accessToken = null!;
        private DateTime _tokenExpiry;

        private readonly ZohoApiOptions _zohoApiOptions;
        private readonly ILogger<ZohoAuthenticateHandler> _logger;
        public ZohoAuthenticateHandler(IOptions<ZohoApiOptions> zohoApiOptions,
                                    ILogger<ZohoAuthenticateHandler> logger)
        {
            _zohoApiOptions = zohoApiOptions.Value;
            _logger = logger;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.Now < _tokenExpiry)
            {
                _logger.LogInformation("GetAccessTokenAsync expire in {_tokenExpiry}", _tokenExpiry);
                return _accessToken;
            }

            var clientId = _zohoApiOptions.ClientId;
            var clientSecret = _zohoApiOptions.ClientSecret;
            var refreshToken = _zohoApiOptions.RefreshToken;
            var scope = _zohoApiOptions.Scope;
            try
            {
                var tokenResponse = await _zohoApiOptions.AuthenticationUrl 
                    .PostUrlEncodedAsync(new
                    {
                        refresh_token= refreshToken,
                        client_id = clientId,
                        client_secret = clientSecret,
                        //code = "1000.39cd2e681bc2c83211580ce9f10a1a9b.2413a9f369ffdbd4073b1c00ea24c02f",
                        scope = scope,
                        grant_type = "refresh_token"
                    })
                    .ReceiveJson<ZohoAccessToken>();

                _accessToken = tokenResponse.access_token;
                _tokenExpiry = DateTime.Now.AddSeconds(tokenResponse.expires_in - 60); // 5 min buffer

                _logger.LogInformation("Successfully obtained Zoho access token");
                return _accessToken;
            }
            catch (FlurlHttpException ex)
            {
                var error = await ex.GetResponseStringAsync();
                _logger.LogError(ex, $"Failed to get access token: {error}");
                throw new Exception($"Failed to get Zoho access token: {error}");
            }
        }
    }
}
