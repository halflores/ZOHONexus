using MassTransit;
using Microsoft.Extensions.Logging;
using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Transit.Publishers.Interface;
using Transit.Contracts.Events;

namespace ZOHONexus.Transit.Publishers.Implementation
{ 
    public class AccountEventPublisher: IAccountEventPublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IBusControl _busControl;
        private readonly ILogger<AccountEventPublisher> _logger;
        public AccountEventPublisher(IPublishEndpoint publishEndpoint,
                                                IBusControl busControl,
                                                ILogger<AccountEventPublisher> logger)
        {
            _publishEndpoint = publishEndpoint;
            _busControl = busControl;
            _logger = logger;
        }
        public async Task PublishAccountCreatedAsync(ZohoAccount payload, int empID)
        {
            try
            {
                int grupo = Convert.ToInt32(payload.SAP_Grupo!.Substring(0, payload.SAP_Grupo!.IndexOf('-')).Trim());
                int tpoDocumento = Convert.ToInt32(payload.SAP_Tipo_Documento!.Substring(0, payload.SAP_Tipo_Documento!.IndexOf('-')).Trim());

                /*
                 * para grupo = 103; Do something for Clientes Corporativos
                        series: 78; Serie para Clientes Corporativos, esto para la generacion del código de cliente
                        Frozen: "tYES" ; Congelar el cliente para que no se pueda usar en transacciones
                   para grupo = 101; Do something for Clientes Minoristas        
                */
                MdoBusinessPartners businessPartner = new MdoBusinessPartners
                {
                    CardCode = payload.SAP_Business_Partner_Code,
                    U_ZOHO_ID = payload.id,
                    CardName = payload.Account_Name,
                    Cellular = payload.Phone,
                    CardForeignName = payload.Account_Name,
                    GroupCode = grupo,
                    Series = grupo == 103? 78 : 76,
                    Frozen = grupo == 103? "tYES" : "tNO",
                    FrozenRemarks = grupo == 103 ? "Inactivo desde ZOHO" : "", // solo acepta 30 caracteres para el comentario
                    Currency = "BS",
                    FederalTaxID = payload.SAP_Nro_Documento,
                    EmailAddress = string.Empty,
                    Territory = 1,
                    ContactPerson = null,
                    SalesPersonCode = empID, //
                    SubjectToWithholdingTax = "boYES",
                    WTCode = "IT",
                    U_Tipo_Documento = tpoDocumento,
                    U_COMPLEFE = null,
                    U_TIPDOC = null,
                    Empleado = null,
                    TipoDocumento = null,
                    ContactEmployees = null,
                    BPAddresses = null
                };

                // Si el código de socio de negocio ya existe, significa que es una actualización
                if (!string.IsNullOrEmpty(payload.SAP_Business_Partner_Code))
                {
                    businessPartner.Frozen = "tNO";
                    businessPartner.FrozenRemarks = ""; // solo acepta 30 caracteres para el comentario
                }

                var eventMessage = new AccountEvent
                {
                    EventType = string.IsNullOrEmpty(payload.SAP_Business_Partner_Code) ? "AccountCreated" : "AccountUpdated",
                    BusinessPartner = businessPartner,
                    Timestamp = DateTime.UtcNow,
                    Source = "Raven",
                    CorrelationId = Guid.NewGuid()
                };

                // Obtener información de conexión
                var rabbitMqHost = _busControl.GetProbeResult().Results
                                        .FirstOrDefault(x => x.Key == "host").Value?.ToString();
                var rabbitMqUser = _busControl.GetProbeResult().Results
                                        .FirstOrDefault(x => x.Key == "user").Value?.ToString();

                _logger.LogInformation("?? Conectando a RabbitMQ Host: {Host}", rabbitMqHost);
                _logger.LogInformation("?? Conectando a RabbitMQ Host: {User}", rabbitMqUser);

                // Verificar que _publishEndpoint no es null
                if (_publishEndpoint == null)
                {
                    _logger.LogError("? _publishEndpoint es null! Verificar configuración de MassTransit");
                    throw new InvalidOperationException("PublishEndpoint no está configurado");
                }

                _logger.LogInformation("?? Publicando evento a RabbitMQ...");
                await _publishEndpoint.Publish<AccountEvent>(eventMessage);

                _logger.LogInformation("? Account event published successfully. CorrelationId: {CorrelationId} {CardCode}",
                                         eventMessage.CorrelationId,
                                         businessPartner.U_ZOHO_ID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Error publishing Account event for Account: {BusinessPartnerId}",
                                        payload.id);
                throw;
            }
        }

        public async Task PublishAccountUpdatedAsync(MdoBusinessPartners businessPartner)
        {
            try
            {
                var eventMessage = new BusinessPartnerEvent
                {
                    EventType = "BusinessPartnerUpdated",
                    BusinessPartner = businessPartner,
                    Timestamp = DateTime.UtcNow,
                    Source = "Raven",
                    CorrelationId = Guid.NewGuid()
                };

                // Verificar que _publishEndpoint no es null
                if (_publishEndpoint == null)
                {
                    _logger.LogError("? _publishEndpoint es null! Verificar configuración de MassTransit");
                    throw new InvalidOperationException("PublishEndpoint no está configurado");
                }

                _logger.LogInformation("?? Publicando evento a RabbitMQ...");
                await _publishEndpoint.Publish<BusinessPartnerEvent>(eventMessage);

                _logger.LogInformation("? BusinessPartner event published successfully. CorrelationId: {CorrelationId}",
                                     eventMessage.CorrelationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Error publishing BusinessPartner event for BusinessPartner: {BusinessPartnerId}",
                                        businessPartner.CardCode);
                throw;
            }

        }

        public Task PublishAccountUpdatedAsync(ZohoAccount payload)
        {
            throw new NotImplementedException();
        }
    }

}
