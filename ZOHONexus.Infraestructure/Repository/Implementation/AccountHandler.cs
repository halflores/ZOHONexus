using Flurl;
using Flurl.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ZOHONexus.Infraestructure.Entity;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using Utils.Helper;

namespace ZOHONexus.Infraestructure.Repository.Implementation
{
    public class AccountHandler : IAccountHandler
    {
        private readonly ZohoApiOptions _zohoApiOptions;
        private readonly IZohoAuthenticateHandler _authenticationHandler;
        private readonly ILogger<AccountHandler> _logger;
        public AccountHandler(IOptions<ZohoApiOptions> zohoApiOptions,
                                IZohoAuthenticateHandler authenticationHandler,
                                ILogger<AccountHandler> logger)
        {
            _zohoApiOptions = zohoApiOptions.Value;
            _authenticationHandler = authenticationHandler;
            _logger = logger;
        }

        public async Task<ZohoAccount> GetAccountAsync(string accountId)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                // Primero obtener 
                var rawResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Accounts/{accountId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .GetStringAsync();

                _logger.LogInformation($"GetAccountAsync Response: {rawResponse}");

                // Deserializar a la estructura correcta
                //var response = JsonConvert.DeserializeObject<ZohoResponse<ZohoAccount>>(rawResponse);
                var response = rawResponse.ToObject<ZohoResponse<ZohoAccount>>();

                if (response?.Data?.Any() == true)
                {
                    var account = response.Data.First();
                    _logger.LogInformation($"Successfully retrieved account: {account.id}");
                    return account;
                }

                _logger.LogWarning($"No account found with ID: {accountId}");
                return null!;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetAccountAsync - Request timed out");
                throw new Exception("GetAccountAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetAccountAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetAccountAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetAccountAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"GetAccountAsync - API error: {errorDetails}");
            }
        }

        public async Task<List<ZohoAccount>> GetAllAccountAsync()
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();
                var response = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Accounts")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    //.WithOAuthBearerToken(accessToken)
                    .GetJsonAsync<ZohoResponse<ZohoAccount>>();
                return response.Data;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetAllAccountAsync - Request timed out");
                throw new Exception("GetAllAccountAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetAllAccountAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetAllAccountAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetAllAccountAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"GetAllAccountAsync - API error: {errorDetails}");
            }
        }

        public async Task<string> CreateAccountAsync(ZohoAccount account)
        {
            var accessToken = await _authenticationHandler.GetAccessTokenAsync();
            try
            {
                var requestBody = new { data = new[] { account } };

                var createResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Accounts")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .PostJsonAsync(requestBody)
                    .ReceiveJson<ZohoCreateResponse>();

                var result = createResponse?.data?.FirstOrDefault();

                if (result?.code == "SUCCESS" && result.details?.id != null)
                {
                    _logger.LogInformation($"Account created successfully in Zoho: {result.details.id}");
                    return result.details.id;
                }
                else
                {
                    var errorMessage = result?.message ?? "Unknown error";
                    _logger.LogError($"Failed to create account in Zoho: {errorMessage}");
                    throw new Exception($"Failed to create account in Zoho: {errorMessage}");
                }
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("CreateAccountAsync - Request timed out");
                throw new Exception("CreateAccountAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("CreateAccountAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("CreateAccountAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var error = await ex.GetResponseStringAsync();
                _logger.LogError(ex, $"CreateAccountAsync - Failed to create account in Zoho: {error}");
                throw new Exception($"CreateAccountAsync - Failed to create account in Zoho: {error}");
            }
        }

        public async Task<string> UpdateAccountAsync(string accountId, ZohoAccount account)
        {
            var accessToken = await _authenticationHandler.GetAccessTokenAsync();

            try
            {
                var requestBody = new { data = new[] { account } };

                var updateResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Accounts/{accountId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .PutJsonAsync(requestBody)
                    .ReceiveJson<ZohoCreateResponse>();

                var result = updateResponse.data?.FirstOrDefault();

                if (result?.code == "SUCCESS")
                {
                    _logger.LogInformation($"Account updated successfully in Zoho: {accountId}");
                    return accountId;
                }
                else
                {
                    _logger.LogError($"Failed to update account in Zoho: {result?.message}");
                    throw new Exception($"Failed to update account in Zoho: {result?.message}");
                }
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("UpdateAccountAsync - Request timed out");
                throw new Exception("UpdateAccountAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("UpdateAccountAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("UpdateAccountAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var error = await ex.GetResponseStringAsync();
                _logger.LogError(ex, $"UpdateAccountAsync - Failed to update account in Zoho: {error}");
                throw new Exception($"UpdateAccountAsync - Failed to update account in Zoho: {error}");
            }
        }

        public async Task<ZohoAccount> GetAccountByBusinessPartnerCodeAsync(string businessPartnerCode)
        {
            var accessToken = await _authenticationHandler.GetAccessTokenAsync();

            try
            {
                var searchQuery = $"SAP_Business_Partner_Code:equals:{businessPartnerCode}";

                var searchResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Accounts/search")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .SetQueryParam("criteria", searchQuery)
                    .GetJsonAsync<ZohoResponse<ZohoAccount>>();

                var account = searchResponse?.Data?.FirstOrDefault();

                if (account != null)
                {
                    _logger.LogInformation($"Found account in Zoho for BP: {businessPartnerCode}");
                    return account;
                }

                _logger.LogWarning($"No account found in Zoho for BP: {businessPartnerCode}");
                return null!;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetAccountByBusinessPartnerCodeAsync - Request timed out");
                throw new Exception("GetAccountByBusinessPartnerCodeAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetAccountByBusinessPartnerCodeAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetAccountByBusinessPartnerCodeAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var error = await ex.GetResponseStringAsync();
                _logger.LogError(ex, $"GetAccountByBusinessPartnerCodeAsync - Failed to search account in Zoho: {error}");
                return null!;
            }
        }
    }
}
