using Microsoft.AspNetCore.Mvc;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using ZOHONexus.Transit.Publishers.Interface;
using ZOHONexus.Transit.Repository.Interface;
using Utils.Helper;

namespace ZOHONexus.WebApi.Controllers
{
    [ApiController]
    [IgnoreAntiforgeryToken]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountHandler _accountHandler;
        private readonly ILogger<AccountController> _logger;
        private readonly IAccountEventPublisher _accountEventPublisher;
        private readonly IWakeUpService _wakeUpService;
        public AccountController(IAccountHandler accountHandler,
                                    IAccountEventPublisher accountEventPublisher,
                                    IWakeUpService wakeUpService,
                                    ILogger<AccountController> logger)
        {
            _accountHandler = accountHandler;
            _accountEventPublisher = accountEventPublisher;
            _wakeUpService = wakeUpService;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetAllAccountsAsync")]
        public async Task<IActionResult> GetAllAccountsAsync()
        {
            try
            {
                List<ZohoAccount> result  = await _accountHandler.GetAllAccountAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllAccountsAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpGet]
        [Route("GetAccountAsync({accountId})")]
        public async Task<IActionResult> GetAccountAsync(string accountId)
        {
            try
            {
                _logger.LogInformation($"Received Zoho accountId: {accountId}");

                ZohoAccount result = await _accountHandler.GetAccountAsync(accountId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAccountAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        //[HttpPost]
        //[Route("CreateAccountAsync")]
        //public async Task<IActionResult> CreateAccountAsync(ZohoAccount zohoAccount)
        //{
        //    try
        //    {
        //        // string result = await _accountHandler.CreateAccountAsync(zohoAccount);
        //        // son obligatorio el id y account_name
        //        _logger.LogInformation("Account created successfully: {AccountName}", zohoAccount.Account_Name);
        //        await _accountEventPublisher.PublishAccountCreatedAsync(zohoAccount);
        //        return Ok(zohoAccount);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "CreateAccountAsync");
        //        throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
        //    }
        //}

        [HttpPatch]
        [Route("UpdateAccountAsync")]
        public async Task<IActionResult> UpdateAccountAsync(ZohoAccount zohoAccount)
        {
            try
            {
                string accountId = zohoAccount.id;
                string result = await _accountHandler.UpdateAccountAsync(accountId, zohoAccount);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateAccountAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpGet]
        [Route("GetAccountByBusinessPartnerCodeAsync")]
        public async Task<IActionResult> GetAccountByBusinessPartnerCodeAsync(ZohoAccount zohoAccount)
        {
            try
            {
                ZohoAccount result = await _accountHandler.GetAccountByBusinessPartnerCodeAsync(zohoAccount.SAP_Business_Partner_Code!);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAccountByBusinessPartnerCodeAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpPost]
        [Route("CreateAccountOnSAP")]
        public async Task<IActionResult> CreateAccountOnSAP()
        {
            try
            {
                _logger.LogInformation("=== ZOHO ACCOUNT WEBHOOK RECEIVED ===");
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

                if (formData.GetValueOrDefault("SAP_Grupo") == null)
                {
                    return BadRequest(new { status = "error", message = "Invalid content type. Expected form data (SAP_Grupo)." });
                }

                if (formData.GetValueOrDefault("SAP_Tipo_Documento") == null)
                {
                    return BadRequest(new { status = "error", message = "Invalid content type. Expected form data (SAP_Tipo_Documento)." });
                }

                // NUEVO: Buscar SAP_Empleado_Id en las cabeceras HTTP
                int sapEmpleadoId = 0 ;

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
                    return BadRequest(new { status = "error", message = "Invalid content type. Expected header data (SAP_Empleado_Id)." });
                }

                // Crear el payload desde los datos del formulario
                var payload = new ZohoAccount
                {
                    id = formData.GetValueOrDefault("accountId")!,
                    Account_Name = formData.GetValueOrDefault("account_Name"),
                    SAP_Business_Partner_Code = formData.GetValueOrDefault("SAP_Business_Partner_Code"),
                    SAP_Grupo = formData.GetValueOrDefault("SAP_Grupo"),
                    SAP_Nro_Documento = formData.GetValueOrDefault("SAP_Nro_Documento") ?? string.Empty,
                    SAP_Tipo_Documento = formData.GetValueOrDefault("SAP_Tipo_Documento"),
                    Website = formData.GetValueOrDefault("Website") ?? string.Empty
                };

                _logger.LogInformation("Final Payload: {Payload}", payload.ToJsonNull());

                // Procesar solo si es creación de cuenta
                if (!string.IsNullOrEmpty(payload.id))
                {
                    // NUEVO: Despertar ElevenCore antes de publicar el mensaje
                    _logger.LogInformation("?? Ensuring ElevenCore is ready before publishing message...");

                    var isReady = await _wakeUpService.EnsureElevenCoreReadyAsync();

                    if (!isReady)
                    {
                        _logger.LogWarning("?? ElevenCore is not ready but proceeding with message publication");
                    }

                    // Publicar el evento, este método maneja la lógica de creación
                    await _accountEventPublisher.PublishAccountCreatedAsync(payload, sapEmpleadoId);
                }

                return Ok(new { status = "success", data = payload });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateAccountOnSAP");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

    }
}
