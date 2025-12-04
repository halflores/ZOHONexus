using Flurl.Http;
using Flurl;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZOHONexus.Infraestructure.Entity;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Utils.Helper;
using Newtonsoft.Json;

namespace ZOHONexus.Infraestructure.Repository.Implementation
{
    public class QuotedHandler: IQuotedHandler
    {
        private readonly ZohoApiOptions _zohoApiOptions;
        private readonly IZohoAuthenticateHandler _authenticationHandler;
        private readonly ILogger<QuotedHandler> _logger;
        public QuotedHandler(IOptions<ZohoApiOptions> zohoApiOptions,
                                IZohoAuthenticateHandler authenticationHandler,
                                ILogger<QuotedHandler> logger)
        {
            _zohoApiOptions = zohoApiOptions.Value;
            _authenticationHandler = authenticationHandler;
            _logger = logger;
        }

        public async Task<ZohoQuotes> GetQuotedAsync(string quotedId)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                // Primero obtener 
                var rawResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Quotes/{quotedId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .GetStringAsync();

                _logger.LogInformation($"GetQuotedAsync Response: {rawResponse}");

                // Deserializar a la estructura correcta
                var response = rawResponse.ToObject<ZohoResponse<ZohoQuotes>>();

                if (response?.Data?.Any() == true)
                {
                    var quoted = response.Data.First();
                    _logger.LogInformation($"Successfully retrieved account: {quoted}");
                    return quoted;
                }

                _logger.LogWarning($"No quoted found with ID: {quotedId}");
                return null!;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetQuotedAsync - Request timed out");
                throw new Exception("GetQuotedAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetQuotedAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetQuotedAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetQuotedAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"GetQuotedAsync - API error: {errorDetails}");
            }
        }

        /**
         * la siguiente rutina no retorna el detalle del presupuesto
         
         */
        public async Task<ZohoQuotes> GetQuotedByQuoteNumberAsync(string quoteNumber)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                var searchQuery = $"Quote_Number:equals:{quoteNumber}";

                var searchResponse = await _zohoApiOptions.BaseUrl
                                            .AppendPathSegment($"/Quotes/search")
                                            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                                            .SetQueryParam("criteria", searchQuery)
                                            .GetStringAsync();

                _logger.LogInformation($"GetQuotedByQuoteNumberAsync Response: {searchResponse}");

                // Deserializar a la estructura correcta
                var response = searchResponse.ToObject<ZohoResponse<ZohoQuotes>>();

                if (response?.Data?.Any() == true)
                {
                    var quoted = response.Data.First();
                    _logger.LogInformation($"Successfully retrieved account: {quoted}");
                    return quoted;
                }

                _logger.LogWarning($"No quoted found with Quote_Number: {quoteNumber}");
                return null!;

            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetQuotedByQuoteNumberAsync - Request timed out");
                throw new Exception("GetQuotedByQuoteNumberAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetQuotedByQuoteNumberAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetQuotedByQuoteNumberAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var error = await ex.GetResponseStringAsync();
                _logger.LogError(ex, $"GetQuotedByQuoteNumberAsync - Failed to search account in Zoho: {error}");
                return null!;
            }
        }


    }
}
