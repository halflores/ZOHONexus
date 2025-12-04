using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using ZOHONexus.Transit.Publishers.Interface;
using ZOHONexus.Transit.Repository.Interface;

namespace ZOHONexus.WebApi.Controllers
{
    [ApiController]
    [IgnoreAntiforgeryToken]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {

        private readonly IProductsHandler _productsHandler;
        private readonly ILogger<ProductController> _logger;
        private readonly IAccountEventPublisher _accountEventPublisher;
        private readonly IWakeUpService _wakeUpService;
        public ProductController(IProductsHandler productsHandler,
                                    IAccountEventPublisher accountEventPublisher,
                                    IWakeUpService wakeUpService,
                                    ILogger<ProductController> logger)
        {
            _productsHandler = productsHandler;
            _accountEventPublisher = accountEventPublisher;
            _wakeUpService = wakeUpService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetAllProductsAsync")]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            try
            {
                //_logger.LogInformation($"Received Zoho webhook: {webhookData.operation}");

                List<ZohoProduct> result = await _productsHandler.GetAllProductsAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllProductsAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpPost]
        [Route("CreateProductAsync")]
        public async Task<IActionResult> CreateProductAsync()
        {
            try
            {
                _logger.LogInformation($"Received Zoho webhook ...(simulacro)");

                ZohoProduct product = new ZohoProduct()
                {
                    ProductCode = "PIN002031",
                    ProductName = "LIJA POR METRO #36 CARACOL",
                    SAP_UomCode = "RL_45m",
                    ProductActive = true
                };

                // Crear en ZOHO
                string newProductId = await _productsHandler.CreateProductAsync(product);

                return Ok(newProductId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateProductAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpGet]
        [Route("GetProductByItemCodeAsync({productCode})sapUomCode({sap_UomCode})")]
        public async Task<IActionResult> GetProductByItemCodeAsync(string productCode, string sap_UomCode)
        {
            try
            {
                ZohoProduct result = await _productsHandler.GetProductByItemCodeAsync(productCode, sap_UomCode);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProductByItemCodeAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }
    }
}
