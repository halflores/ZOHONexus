using Flurl;
using Flurl.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZOHONexus.Infraestructure.Entity;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Repository.Implementation
{
    public class ContactsHandler : IContactsHandler
    {
        private readonly ZohoApiOptions _zohoApiOptions;
        private readonly IZohoAuthenticateHandler _authenticationHandler;
        private readonly ILogger<AccountHandler> _logger;
        public ContactsHandler(IOptions<ZohoApiOptions> zohoApiOptions,
                                IZohoAuthenticateHandler authenticationHandler,
                                ILogger<AccountHandler> logger)
        {
            _zohoApiOptions = zohoApiOptions.Value;
            _authenticationHandler = authenticationHandler;
            _logger = logger;
        }

        public async Task<List<ZohoContacts>> GetAllContactsAsync()
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();
                var response = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Contacts")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .WithOAuthBearerToken(accessToken)
                    .GetJsonAsync<ZohoResponse<ZohoContacts>>();
                return response.Data;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetAllContactsAsync - Request timed out");
                throw new Exception("GetAllContactsAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetAllContactsAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetAllContactsAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetAllContactsAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"GetAllContactsAsync - API error: {errorDetails}");
            }
        }

        public async Task<ZohoContacts> GetContactAsync(string contactId)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();
                var response = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Contacts/{contactId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .WithOAuthBearerToken(accessToken)
                    .GetJsonAsync<ZohoResponse<ZohoContacts>>();
                return response.Data.FirstOrDefault()!;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetContactAsync - Request timed out");
                throw new Exception("GetContactAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetContactAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetContactAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetContactAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"GetAllContactsAsync - API error: {errorDetails}");
            }
        }
    }
}
