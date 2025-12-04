using Flurl;
using Flurl.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZOHONexus.Infraestructure.Entity;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using System.Text.Json;
using Utils.Helper;

namespace ZOHONexus.Infraestructure.Repository.Implementation
{
    public class ProductsHandler : IProductsHandler
    {
        private readonly ZohoApiOptions _zohoApiOptions;
        private readonly IZohoAuthenticateHandler _authenticationHandler;
        private readonly ILogger<ProductsHandler> _logger;
        public ProductsHandler(IOptions<ZohoApiOptions> zohoApiOptions,
                                IZohoAuthenticateHandler authenticationHandler,
                                ILogger<ProductsHandler> logger)
        {
            _zohoApiOptions = zohoApiOptions.Value;
            _authenticationHandler = authenticationHandler;
            _logger = logger;
        }

        public async Task<List<ZohoProduct>> GetAllProductsAsync()
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                // Primero obtener respuesta cruda para debug
                var rawResponse = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Products")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .GetStringAsync();

                _logger.LogInformation($"GetAllProductsAsync Response: {rawResponse}");

                // Deserializar a la estructura correcta
                var response = rawResponse.ToObject<ZohoResponse<ZohoProduct>>();

                if (response?.Data?.Any() == true)
                {
                    var products = response.Data;
                    _logger.LogInformation($"Successfully retrieved products: {products}");
                    return products;
                }

                return new List<ZohoProduct>();
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetAllProductsAsync - Request timed out");
                throw new Exception("GetAllProductsAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetAllProductsAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetAllProductsAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetAllProductsAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllProductsAsync - Error inesperado: {ex.Message}");
                throw new ApplicationException("Error inesperado en la operación", ex);
            }
        }

        public async Task<ZohoProduct> GetProductByIdAsync(string productId)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();
                var response = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Products/{productId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .GetStringAsync();

                _logger.LogInformation($"GetProductByIdAsync Response: {response}");
                var productResponse = response.ToObject<ZohoResponse<ZohoProduct>>();

                if (productResponse?.Data?.Any() == true)
                {
                    var product = productResponse.Data.First();
                    _logger.LogInformation($"Successfully retrieved product: {product.Id}");
                    return product;
                }

                _logger.LogWarning($"No product found with ID: {productId}");
                return null!;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetProductByIdAsync - Request timed out");
                throw new Exception("GetProductByIdAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetProductByIdAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetProductByIdAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"GetProductByIdAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"GetProductByIdAsync - API error: {errorDetails}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetProductByIdAsync - Error inesperado: {ex.Message}");
                throw new ApplicationException("Error inesperado en la operación", ex);
            }
        }

        public async Task<string> CreateProductAsync(ZohoProduct product)
        {
            var requestBody = new { data = new[] { product } };

            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                // Log con System.Text.Json para ver exactamente qué enviará Flurl
                var jsonToSend = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                _logger.LogInformation($"CreateProductAsync - JSON que se enviará: {jsonToSend}");


                _logger.LogInformation($"CreateProductAsync - Requesting to create product: {requestBody.ToJsonNull()}");

                var response = await _zohoApiOptions.BaseUrl
                                        .AppendPathSegment($"/Products")
                                        .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                                        .PostJsonAsync(requestBody)
                                        .ReceiveJson<ZohoCreateResponse>();

                _logger.LogInformation($"CreateProductAsync - Response: {response.ToJsonNull()}");

                var result = response?.data?.FirstOrDefault();

                if (result?.code == "SUCCESS" && result.details?.id != null)
                {
                    _logger.LogInformation($"Product created successfully in Zoho: {result.details.id}");
                    return result.details.id;
                }
                else
                {
                    var errorMessage = result?.message ?? "Unknown error";
                    _logger.LogError($"Failed to create product in Zoho: {errorMessage}");
                    throw new Exception($"Failed to create product in Zoho: {errorMessage}");
                }
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("CreateProductAsync - Request timed out");
                throw new Exception("CreateProductAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("CreateProductAsync - Unauthorized - refreshing token");
                throw new Exception("CreateProductAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 400)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"CreateProductAsync - Bad Request (400): {errorDetails}");
                _logger.LogError($"CreateProductAsync - Request body was: {requestBody.ToJsonNull()}");
                throw new Exception($"CreateProductAsync - Invalid data sent to API: {errorDetails}");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"CreateProductAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"CreateProductAsync - API error: {errorDetails}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateProductAsync - Error inesperado: {ex.Message}");
                throw new ApplicationException("Error inesperado en la operación", ex);
            }
        }

        public async Task<string> UpdateProductAsync(string productId, ZohoProduct product)
        {
            var requestBody = new { data = new[] { product } };
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                // Log con System.Text.Json para ver exactamente qué enviará Flurl
                var jsonToSend = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                _logger.LogInformation($"UpdateProductAsync - JSON que se enviará: {jsonToSend}");

                _logger.LogInformation($"UpdateProductAsync - Requesting to update product ID: {productId} with data: {product.ToJsonNull()}");

                var response = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Products/{productId}")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .PutJsonAsync(requestBody)
                    .ReceiveJson<ZohoCreateResponse>();

                _logger.LogInformation($"UpdateProductAsync - Response: {response.ToJsonNull()}");

                var result = response.data?.FirstOrDefault();

                if (result?.code == "SUCCESS")
                {
                    _logger.LogInformation($"Product updated successfully in Zoho: {productId}");
                    return productId;
                }
                else
                {
                    _logger.LogError($"Failed to update product in Zoho: {result?.message}");
                    throw new Exception($"Failed to update product in Zoho: {result?.message}");
                }
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("UpdateProductAsync - Request timed out");
                throw new Exception("UpdateProductAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("UpdateProductAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("UpdateProductAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"UpdateProductAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"UpdateProductAsync - API error: {errorDetails}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateProductAsync - Error inesperado: {ex.Message}");
                throw new ApplicationException("Error inesperado en la operación", ex);
            }
        }

        //public async Task<bool> DeleteProductAsync(string productId)
        //{
        //    try
        //    {
        //        var accessToken = await _authenticationHandler.GetAccessTokenAsync();
        //        var response = await _zohoApiOptions.BaseUrl
        //            .AppendPathSegment($"/Products/{productId}")
        //            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
        //            .WithOAuthBearerToken(accessToken)
        //            .DeleteAsync()
        //            .ReceiveJson<ZohoResponse<ZohoProducts>>();
        //        return response.Data.Any();
        //    }
        //    catch (FlurlHttpTimeoutException)
        //    {
        //        _logger.LogError("DeleteProductAsync - Request timed out");
        //        throw new Exception("DeleteProductAsync - Request timed out");
        //    }
        //    catch (FlurlHttpException ex) when (ex.StatusCode == 401)
        //    {
        //        _logger.LogError("DeleteProductAsync - Unauthorized - refreshing token");
        //        //await RefreshToken();
        //        throw new Exception("DeleteProductAsync - Unauthorized access");
        //    }
        //    catch (FlurlHttpException ex)
        //    {
        //        var errorDetails = await ex.GetResponseStringAsync();
        //        _logger.LogError($"DeleteProductAsync - HTTP error {ex.StatusCode}: {errorDetails}");
        //        throw new Exception($"DeleteProductAsync - API error: {errorDetails}");
        //    }
        //}

        public async Task<List<ZohoProduct>> SearchProductsAsync(string searchTerm)
        {
            try
            {
                var accessToken = await _authenticationHandler.GetAccessTokenAsync();

                var searchQuery = $"Product_Name:equals:contains:{searchTerm}";

                var response = await _zohoApiOptions.BaseUrl
                    .AppendPathSegment($"/Products/search")
                    .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                    .SetQueryParam("criteria", searchQuery)
                    .GetJsonAsync<ZohoResponse<ZohoProduct>>();

                _logger.LogInformation($"SearchProductsAsync - Search term: {searchTerm}, Response: {response.ToJsonNull()}");
                
                return response.Data;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("SearchProductsAsync - Request timed out");
                throw new Exception("SearchProductsAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("SearchProductsAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("SearchProductsAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var errorDetails = await ex.GetResponseStringAsync();
                _logger.LogError($"SearchProductsAsync - HTTP error {ex.StatusCode}: {errorDetails}");
                throw new Exception($"SearchProductsAsync - API error: {errorDetails}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SearchProductsAsync - Error inesperado: {ex.Message}");
                throw new ApplicationException("Error inesperado en la operación", ex);
            }
        }

        public async Task<ZohoProduct> GetProductByItemCodeAsync(string itemCode, string salesUnit)
        {
            var accessToken = await _authenticationHandler.GetAccessTokenAsync();

            try
            {
                var searchQuery = $"((Product_Code:equals:{itemCode})and(SAP_UomCode:equals:{salesUnit}))";
                //var searchQuery = $"Product_Code:equals:{itemCode}";

                //var searchResponse = await _zohoApiOptions.BaseUrl
                //                            .AppendPathSegment($"/Products/search")
                //                            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                //                            .SetQueryParam("criteria", searchQuery)
                //                            .GetJsonAsync<ZohoResponse<ZohoProduct>>();

                //var product = searchResponse?.Data?.FirstOrDefault();

                //if (product != null)
                //{
                //    _logger.LogInformation($"Found product in Zoho for item: {itemCode} and SAP_UomCode:{salesUnit}");
                //    return product;
                //}

                // Primero obtener 
                var rawResponse = await _zohoApiOptions.BaseUrl
                                            .AppendPathSegment($"/Products/search")
                                            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
                                            .SetQueryParam("criteria", searchQuery)
                                            .GetStringAsync();

                _logger.LogInformation($"GetProductByItemCodeAsync Response: {rawResponse}");

                // Deserializar a la estructura correcta
                var response = rawResponse.ToObject<ZohoResponse<ZohoProduct>>();

                if (response?.Data?.Any() == true)
                {
                    var quoted = response.Data.First();
                    _logger.LogInformation($"Successfully retrieved account: {quoted}");
                    return quoted;
                }


                _logger.LogWarning($"No product found in Zoho for item: {itemCode} and SAP_UomCode:{salesUnit}");
                return null!;
            }
            catch (FlurlHttpTimeoutException)
            {
                _logger.LogError("GetProductByItemCodeAsync - Request timed out");
                throw new Exception("GetProductByItemCodeAsync - Request timed out");
            }
            catch (FlurlHttpException ex) when (ex.StatusCode == 401)
            {
                _logger.LogError("GetProductByItemCodeAsync - Unauthorized - refreshing token");
                //await RefreshToken();
                throw new Exception("GetProductByItemCodeAsync - Unauthorized access");
            }
            catch (FlurlHttpException ex)
            {
                var error = await ex.GetResponseStringAsync();
                _logger.LogError(ex, $"GetProductByItemCodeAsync - Failed to search account in Zoho: {error}");
                return null!;
            }
        }

        //public async Task<List<ZohoProducts>> GetProductsByCategoryAsync(string categoryId)
        //{
        //    try
        //    {
        //        var accessToken = await _authenticationHandler.GetAccessTokenAsync();
        //        var response = await _zohoApiOptions.BaseUrl
        //            .AppendPathSegment($"/Products?criteria=(Product_Category_Id:equals:{categoryId})")
        //            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
        //            .WithOAuthBearerToken(accessToken)
        //            .GetJsonAsync<ZohoResponse<ZohoProducts>>();
        //        return response.Data;
        //    }
        //    catch (FlurlHttpTimeoutException)
        //    {
        //        _logger.LogError("GetProductsByCategoryAsync - Request timed out");
        //        throw new Exception("GetProductsByCategoryAsync - Request timed out");
        //    }
        //    catch (FlurlHttpException ex) when (ex.StatusCode == 401)
        //    {
        //        _logger.LogError("GetProductsByCategoryAsync - Unauthorized - refreshing token");
        //        //await RefreshToken();
        //        throw new Exception("GetProductsByCategoryAsync - Unauthorized access");
        //    }
        //    catch (FlurlHttpException ex)
        //    {
        //        var errorDetails = await ex.GetResponseStringAsync();
        //        _logger.LogError($"GetProductsByCategoryAsync - HTTP error {ex.StatusCode}: {errorDetails}");
        //        throw new Exception($"GetProductsByCategoryAsync - API error: {errorDetails}");
        //    }
        //}

        //public async Task<List<ZohoProducts>> GetProductsByVendorAsync(string vendorId)
        //{
        //    try
        //    {
        //        var accessToken = await _authenticationHandler.GetAccessTokenAsync();
        //        var response = await _zohoApiOptions.BaseUrl
        //            .AppendPathSegment($"/Products?criteria=(Vendor_Id:equals:{vendorId})")
        //            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
        //            .WithOAuthBearerToken(accessToken)
        //            .GetJsonAsync<ZohoResponse<ZohoProducts>>();
        //        return response.Data;
        //    }
        //    catch (FlurlHttpTimeoutException)
        //    {
        //        _logger.LogError("GetProductsByVendorAsync - Request timed out");
        //        throw new Exception("GetProductsByVendorAsync - Request timed out");
        //    }
        //    catch (FlurlHttpException ex) when (ex.StatusCode == 401)
        //    {
        //        _logger.LogError("GetProductsByVendorAsync - Unauthorized - refreshing token");
        //        //await RefreshToken();
        //        throw new Exception("GetProductsByVendorAsync - Unauthorized access");
        //    }
        //    catch (FlurlHttpException ex)
        //    {
        //        var errorDetails = await ex.GetResponseStringAsync();
        //        _logger.LogError($"GetProductsByVendorAsync - HTTP error {ex.StatusCode}: {errorDetails}");
        //        throw new Exception($"GetProductsByVendorAsync - API error: {errorDetails}");
        //    }
        //}

        //public async Task<List<ZohoProducts>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        //{
        //    try
        //    {
        //        var accessToken = await _authenticationHandler.GetAccessTokenAsync();
        //        var response = await _zohoApiOptions.BaseUrl
        //            .AppendPathSegment($"/Products?criteria=(Unit_Price:between:{minPrice},{maxPrice})")
        //            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
        //            .WithOAuthBearerToken(accessToken)
        //            .GetJsonAsync<ZohoResponse<ZohoProducts>>();
        //        return response.Data;
        //    }
        //    catch (FlurlHttpTimeoutException)
        //    {
        //        _logger.LogError("GetProductsByPriceRangeAsync - Request timed out");
        //        throw new Exception("GetProductsByPriceRangeAsync - Request timed out");
        //    }
        //    catch (FlurlHttpException ex) when (ex.StatusCode == 401)
        //    {
        //        _logger.LogError("GetProductsByPriceRangeAsync - Unauthorized - refreshing token");
        //        //await RefreshToken();
        //        throw new Exception("GetProductsByPriceRangeAsync - Unauthorized access");
        //    }
        //    catch (FlurlHttpException ex)
        //    {
        //        var errorDetails = await ex.GetResponseStringAsync();
        //        _logger.LogError($"GetProductsByPriceRangeAsync - HTTP error {ex.StatusCode}: {errorDetails}");
        //        throw new Exception($"GetProductsByPriceRangeAsync - API error: {errorDetails}");
        //    }
        //}

        //public async Task<List<ZohoProducts>> GetProductsByCustomFieldAsync(string fieldName, string fieldValue)
        //{
        //    try
        //    {
        //        var accessToken = await _authenticationHandler.GetAccessTokenAsync();
        //        var response = await _zohoApiOptions.BaseUrl
        //            .AppendPathSegment($"/Products?criteria=({fieldName}:equals:{fieldValue})")
        //            .WithHeader("Authorization", $"Zoho-oauthtoken {accessToken}")
        //            .WithOAuthBearerToken(accessToken)
        //            .GetJsonAsync<ZohoResponse<ZohoProducts>>();
        //        return response.Data;
        //    }
        //    catch (FlurlHttpTimeoutException)
        //    {
        //        _logger.LogError("GetProductsByCustomFieldAsync - Request timed out");
        //        throw new Exception("GetProductsByCustomFieldAsync - Request timed out");
        //    }
        //    catch (FlurlHttpException ex) when (ex.StatusCode == 401)
        //    {
        //        _logger.LogError("GetProductsByCustomFieldAsync - Unauthorized - refreshing token");
        //        //await RefreshToken();
        //        throw new Exception("GetProductsByCustomFieldAsync - Unauthorized access");
        //    }
        //    catch (FlurlHttpException ex)
        //    {
        //        var errorDetails = await ex.GetResponseStringAsync();
        //        _logger.LogError($"GetProductsByCustomFieldAsync - HTTP error {ex.StatusCode}: {errorDetails}");
        //        throw new Exception($"GetProductsByCustomFieldAsync - API error: {errorDetails}");
        //    }
        //}   


    }
}
