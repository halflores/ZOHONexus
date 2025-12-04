using Flurl;
using Flurl.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZOHONexus.Infraestructure.Constants;
using ZOHONexus.Infraestructure.Entity;
using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Repository.Interfaz;

namespace ZOHONexus.Infraestructure.Repository.Implementation
{
    public class SAPAuthenticateHandler : ISAPAuthenticateHandler
    {
        private readonly ElevenApiOptions _elevenApiOptions;
        private readonly ILogger<SAPAuthenticateHandler> _logger;
        public SAPAuthenticateHandler(IOptions<ElevenApiOptions> elevenApiOptions,
                                        ILogger<SAPAuthenticateHandler> logger)
        {
            _elevenApiOptions = elevenApiOptions.Value;
            _logger = logger;
        }

        public SAPAuthenticatedResponse SingIn()
        {
            try
            {
                var request = new SAPLogin
                {
                    login = _elevenApiOptions.User,
                    password = _elevenApiOptions.Password,
                };

                SAPAuthenticatedResponse result = _elevenApiOptions.BaseUrl
                    .AppendPathSegments("Authenticate", "login")
                    .WithHeader(RequestConstants.UserAgent, RequestConstants.UserAgentValue)
                    .WithHeader(RequestConstants.ContentType, RequestConstants.ContentTypeValue)
                    .PostJsonAsync(request)
                    .ReceiveJson<SAPAuthenticatedResponse>().Result;

                RequestConstants.Application["token"] = result.Token!;
                RequestConstants.Application["userId"] = result.User!;

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SingIn");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }

        }

    }
}
