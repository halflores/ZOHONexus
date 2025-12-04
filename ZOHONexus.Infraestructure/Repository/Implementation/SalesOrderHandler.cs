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
using System.Text;
using System.Threading.Tasks;
using Utils.Helper;

namespace ZOHONexus.Infraestructure.Repository.Implementation
{
    public class SalesOrderHandler: ISalesOrderHandler
    {
        private readonly ZohoApiOptions _zohoApiOptions;
        private readonly IZohoAuthenticateHandler _authenticationHandler;
        private readonly ILogger<SalesOrderHandler> _logger;
        public SalesOrderHandler(IOptions<ZohoApiOptions> zohoApiOptions,
                                    IZohoAuthenticateHandler authenticationHandler,
                                    ILogger<SalesOrderHandler> logger)
        {
            _zohoApiOptions = zohoApiOptions.Value;
            _authenticationHandler = authenticationHandler;
            _logger = logger;
        }

        public async Task<ZohoSalesOrder> GetSalesOrderAsync(string orderId)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                // Primero obtener 
                var rawResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Sales_Orders/{orderId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .GetStringAsync();

                _logger.LogInformation($"GetSalesOrderAsync Response: {rawResponse}");

                try
                {
                    // Deserializar a la estructura correcta
                    var response = rawResponse.ToObject<ZohoResponse<ZohoSalesOrder>>();

                    if (response?.Data?.Any() == true)
                    {
                        var order = response.Data.First();
                        _logger.LogInformation($"Successfully retrieved order: {order.ToJsonNull()}");
                        return order;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Problemas al deserializar la respuesta: {ex.Message}");
                    throw;
                }

                _logger.LogWarning($"No quoted found with ID: {orderId}");
                return null!;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetSalesOrderAsync - Request timed out");
                throw new Exception("GetSalesOrderAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetSalesOrderAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetSalesOrderAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetSalesOrderAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"GetSalesOrderAsync - API error: {errorDetails}");
            }
        }

        /**
         * la siguiente rutina no retorna el detalle del presupuesto
         */
        public async Task<ZohoSalesOrder> GetSalesOrderByQuoteNumberAsync(string quoteNumber)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                var searchQuery = $"SO_Number:equals:{quoteNumber}";

                var searchResponse = await _zohoApiOptions.BaseUrl
                                            .AppendPathSegment($"/Sales_Orders/search")
                                            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                                            .SetQueryParam("criteria", searchQuery)
                                            .GetStringAsync();

                _logger.LogInformation($"GetSalesOrderByQuoteNumberAsync Response: {searchResponse}");

                try 
                {
                    // Deserializar a la estructura correcta
                    var response = searchResponse.ToObject<ZohoResponse<ZohoSalesOrder>>();

                    if (response?.Data?.Any() == true)
                    {
                        var quoted = response.Data.First();
                        _logger.LogInformation($"Successfully retrieved account: {quoted}");
                        return quoted;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Problemas al deserializar la respuesta: {ex.Message}");
                    throw;
                }

                _logger.LogWarning($"No quoted found with Quote_Number: {quoteNumber}");
                return null!;

            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetSalesOrderByQuoteNumberAsync - Request timed out");
                throw new Exception("GetSalesOrderByQuoteNumberAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetSalesOrderByQuoteNumberAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetSalesOrderByQuoteNumberAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var error = await ex.GetResponseStringAsync();
                _logger.LogError(ex, $"GetSalesOrderByQuoteNumberAsync - Failed to search account in Zoho: {error}");
                return null!;
            }
        }

        public async Task<string> UpdateSalesOrderAsync(string salesOrderId, ZohoSalesOrder salesOrder)
        {
            var accessToken = await _authenticationHandler.GetAccessTokenAsync();

            try
            {
                var requestBody = new { data = new[] { salesOrder } };

                var updateResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Sales_Orders/{salesOrderId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .PutJsonAsync(requestBody)
                    .ReceiveJson<ZohoCreateResponse>();

                var result = updateResponse.data?.FirstOrDefault();

                if (result?.code == "SUCCESS")
                {
                    _logger.LogInformation($"Sales Order updated successfully in Zoho: {salesOrderId}");
                    return salesOrderId;
                }
                else
                {
                    _logger.LogError($"Failed to update Sales Order in Zoho: {result?.message}");
                    throw new Exception($"Failed to update Sales Order in Zoho: {result?.message}");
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

    }
}
