using Flurl.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Implementation;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using ZOHONexus.Transit.Publishers.Implementation;
using ZOHONexus.Transit.Publishers.Interface;
using ZOHONexus.Transit.Repository.Interface;
using Utils.Helper;

namespace ZOHONexus.WebApi.Controllers
{
    [ApiController]
    [IgnoreAntiforgeryToken]
    [Route("api/[controller]")]
    public class SalesOrdersController : ControllerBase
    {
        private readonly IAccountHandler _accountHandler;
        private readonly ISalesOrderEventPublisher _salesOrderEventPublisher;
        private readonly ISalesOrderHandler _salesOrderHandler;
        private readonly ILogger<SalesOrdersController> _logger;
        private readonly IAccountEventPublisher _accountEventPublisher;
        private readonly IWakeUpService _wakeUpService;
        public SalesOrdersController(IAccountHandler accountHandler,
                                    ISalesOrderEventPublisher salesOrderEventPublisher,
                                    ISalesOrderHandler salesOrderHandler,
                                    IAccountEventPublisher accountEventPublisher,
                                    IWakeUpService wakeUpService,
                                    ILogger<SalesOrdersController> logger)
        {
            _salesOrderHandler = salesOrderHandler;
            _salesOrderEventPublisher = salesOrderEventPublisher;
            _accountHandler = accountHandler;
            _accountEventPublisher = accountEventPublisher;
            _wakeUpService = wakeUpService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetSalesOrderAsync({orderId})")]
        public async Task<IActionResult> GetSalesOrderAsync(string orderId)
        {
            try
            {
                _logger.LogInformation($"Received Zoho orderId: {orderId}");

                ZohoSalesOrder? result = await _salesOrderHandler.GetSalesOrderAsync(orderId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSalesOrderAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpGet]
        [Route("GetSalesOrderByQuoteNumberAsync({quoteNumber})")]
        public async Task<IActionResult> GetSalesOrderByQuoteNumberAsync(string quoteNumber)
        {
            try
            {
                _logger.LogInformation($"Received Zoho Quote_Number: {quoteNumber}");

                ZohoSalesOrder result =  await _salesOrderHandler.GetSalesOrderByQuoteNumberAsync(quoteNumber);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSalesOrderByQuoteNumberAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpPost]
        [Route("CreateSalesOrdersOnSAP")]
        public async Task<IActionResult> CreateSalesOrdersOnSAP()
        {
            try
            {
                _logger.LogInformation("=== ZOHO SALES ORDERS WEBHOOK RECEIVED ===");
                _logger.LogInformation("Content-Type: {ContentType}", Request.ContentType);

                // NUEVO: Log de todas las cabeceras HTTP
                _logger.LogInformation("=== HTTP HEADERS ===");
                foreach (var header in Request.Headers)
                {
                    _logger.LogInformation("Header: {Key} = {Value}", header.Key, string.Join(", ", header.Value!));
                }

                // Leer todos los datos del formulario
                var formData = new Dictionary<string, string>();

                if (Request.HasFormContentType)
                {
                    foreach (var item in Request.Form)
                    {
                        formData[item.Key] = item.Value.ToString();
                        _logger.LogInformation("Form Field: {Key} = {Value}", item.Key, item.Value);
                    }
                }
                else
                {
                    _logger.LogInformation("Invalid content type. Expected form data.");
                    return BadRequest(new { status = "error", message = "Invalid content type. Expected form data." });
                }

                // NUEVO: Buscar SAP_Empleado_Id en las cabeceras HTTP
                int sapEmpleadoId = 0;

                // Revisar cabeceras comunes donde podría estar
                var possibleHeaderNames = new[] {
                    "SAP_Empleado_Id",
                    "X-SAP-Empleado-Id",
                    "X-SAP_Empleado_Id",
                    "sap-empleado-id",
                    "X-Zoho-SAP-Empleado-Id"
                };

                foreach (var headerName in possibleHeaderNames)
                {
                    if (Request.Headers.ContainsKey(headerName))
                    {
                        string Id = Request.Headers[headerName].FirstOrDefault()!;
                        sapEmpleadoId = Convert.ToInt32(Id);
                        _logger.LogInformation("Found SAP_Empleado_Id in header '{HeaderName}': {Value}", headerName, sapEmpleadoId);
                        break;
                    }
                }

                if (sapEmpleadoId == 0)
                {
                    return BadRequest(new { status = "error", message = "Invalid content type. Expected header data SAP_Empleado_Id (SAP_Empleado_Id)." });
                }

                // Crear el payload desde los datos del formulario
                var payload = new ZohoSalesOrder
                {
                    Id = formData.GetValueOrDefault("Sales_Orders_ID")!,
                }; 

                _logger.LogInformation("Final Payload: {Payload}", payload.ToJsonNull());

                // Procesar solo si es creación de cuenta
                if (!string.IsNullOrEmpty(payload.Id))
                {
                    _logger.LogInformation("?? Raven prepares to get zohoSalesOrder");

                    ZohoSalesOrder zohoSalesOrder = await _salesOrderHandler.GetSalesOrderAsync(payload.Id);

                    if (zohoSalesOrder == null)
                    {
                        _logger.LogInformation("?? Invalid sales order. Expected data.");
                        return BadRequest(new { status = "error", message = "Invalid content. Expected zoho sales order." });
                    }

                    _logger.LogInformation("?? Raven got the next sales order to publishing ... {zohoSalesOrder}", zohoSalesOrder.ToJsonNull());

                    // Despertar ElevenCore antes de publicar el mensaje
                    _logger.LogInformation("?? Ensuring ElevenCore is ready before publishing message...");

                    var isReady = await _wakeUpService.EnsureElevenCoreReadyAsync();

                    if (!isReady)
                    {
                        _logger.LogWarning("?? ElevenCore is not ready but proceeding with message publication");
                    }

                    // Publicar el evento, este método maneja la lógica de creación
                    await _salesOrderEventPublisher.PublishSalesOrderCreatedAsync(zohoSalesOrder, sapEmpleadoId);
                }

                return Ok(new { status = "success", data = payload });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateSalesOrdersOnSAP");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }

        }
    
    }
}
