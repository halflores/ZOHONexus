using Microsoft.Extensions.Logging;
using MassTransit;
using ZOHONexus.Transit.Repository.Interface;
using Transit.Contracts;
using Transit.Contracts.Events;
using MassTransit.Transports;
using ZOHONexus.Infraestructure.Model.ZOHO;
using Utils.Helper;

namespace ZOHONexus.Transit.Consumers
{
    public class BusinessPartnerEventConsumer : 
        IConsumer<BusinessPartnerEvent>,
        IConsumer<BusinessPartnerConfirmationEvent>
    {
        private readonly IBusinessPartnerToZohoHandler _businessPartnerToZohoHandler;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<BusinessPartnerEventConsumer> _logger;

        public BusinessPartnerEventConsumer(IBusinessPartnerToZohoHandler businessPartnerToZohoHandler,
                                                IPublishEndpoint publishEndpoint,
                                                ILogger<BusinessPartnerEventConsumer> logger)
        {
            _businessPartnerToZohoHandler = businessPartnerToZohoHandler;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BusinessPartnerEvent> context)
        {
            _logger.LogInformation("=== CONSUMER BusinessPartnerEventConsumer DEBUG INFO ===");
            _logger.LogInformation("MessageId: {MessageId}", context.MessageId);
            _logger.LogInformation("CorrelationId: {CorrelationId}", context.CorrelationId);
            _logger.LogInformation("ConversationId: {ConversationId}", context.ConversationId);
            _logger.LogInformation("InitiatorId: {InitiatorId}", context.InitiatorId);
            _logger.LogInformation("RequestId: {RequestId}", context.RequestId);
            _logger.LogInformation("ReceiveContext.InputAddress: {InputAddress}", context.ReceiveContext.InputAddress);
            _logger.LogInformation("SourceAddress: {SourceAddress}", context.SourceAddress);
            _logger.LogInformation("DestinationAddress: {DestinationAddress}", context.DestinationAddress);
            _logger.LogInformation("Headers: {@Headers}", context.Headers.GetAll());
            _logger.LogInformation("=== END DEBUG INFO ===");

            var envelope = context.Message;
            var messageId = context.MessageId?.ToString() ?? "unknown";
            var businessPartnerEvent = envelope;

            _logger.LogInformation(
                "Processing BusinessPartner event. MessageId: {MessageId}, Action: {Action}, BusinessPartnerCode: {Code}",
                messageId, businessPartnerEvent!.EventType, businessPartnerEvent.BusinessPartner!.CardCode);

            try
            {
                await ProcessBusinessPartnerEventAsync(businessPartnerEvent!, context.CorrelationId);

                _logger.LogInformation(
                    "BusinessPartner event processed successfully. MessageId: {MessageId}",
                    messageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error processing BusinessPartner event. MessageId: {MessageId}, BusinessPartnerCode: {Code}",
                    messageId, businessPartnerEvent!.BusinessPartner!.CardCode);

                // Enviar confirmación de error
                await SendConfirmationEvent(context.CorrelationId, "SAP", "ZOHO",
                    new BusinessPartnerSyncData
                    {
                        SapCardCode = envelope.BusinessPartner?.CardCode,
                        IsSuccessful = false,
                        ErrorMessage = ex.Message
                    });
                throw;
            }
        }

        // Consume confirmaciones desde SAP
        public async Task Consume(ConsumeContext<BusinessPartnerConfirmationEvent> context)
        {
            var confirmation = context.Message;

            if (confirmation.TargetSystem != "ZOHO") 
                return; // No es para nosotros

            _logger.LogInformation(
                "Processing confirmation from SAP. CorrelationId: {CorrelationId}, Success: {Success}, message {message}",
                confirmation.OriginalCorrelationId, confirmation.SyncData!.IsSuccessful, context.Message);

            if (confirmation.SyncData.IsSuccessful)
            {
                // Actualizar ZOHO con el CardCode de SAP
                await UpdateZohoWithSapCardCode(confirmation.SyncData);
            }
            else
            {
                _logger.LogError("SAP failed to process Account: {Error}",
                    confirmation.SyncData.ErrorMessage);
            }
        }

        private async Task ProcessBusinessPartnerEventAsync(BusinessPartnerEvent message, Guid? correlationId)
        {
            _logger.LogInformation("Processing message: {Message}", message);

            if (message == null)
            {
                throw new ArgumentException("Invalid message format");
            }

            switch (message.EventType)
            {
                case "BusinessPartnerCreated":
                    await HandleBusinessPartnerCreatedFromSapAsync(message, correlationId);
                    break;

                case "BusinessPartnerUpdated":
                    await HandleBusinessPartnerUpdatedAsync(message);
                    break;

                default:
                    _logger.LogWarning("Unknown event type: {EventType}", message.EventType);
                    break;
            }
        }

        private async Task HandleBusinessPartnerCreatedFromSapAsync(BusinessPartnerEvent eventMessage, Guid? correlationId)
        {
            _logger.LogInformation("Handling BusinessPartnerCreated event for: {CardCode}",
                eventMessage.BusinessPartner?.CardCode);

            // Verificar si ya existe
            ZohoAccount existingAccountId = await _businessPartnerToZohoHandler.BusinessPartnerExistsAsync(eventMessage.BusinessPartner?.CardCode!);

            if (!(existingAccountId == null))
            {
                _logger.LogWarning("Account already exists: {CardCode} - accountId: {accountId}",
                    eventMessage.BusinessPartner?.CardCode, existingAccountId);
                return;
            }

            // Crear en ZOHO
            string newAccountId = await _businessPartnerToZohoHandler.CreateBusinessPartnerAsync(eventMessage.BusinessPartner!);

            if (string.IsNullOrEmpty(newAccountId))
            {
                throw new Exception($"Failed to create account in ZOHO: {eventMessage.BusinessPartner!.CardCode}");
            }

            _logger.LogInformation("Account created in ZOHO: {AccountId}", newAccountId);

            // Enviar confirmación a SAP con el AccountId generado
            // source: ZOHO, target: SAP
            await SendConfirmationEvent(correlationId, "ZOHO", "SAP",
                new BusinessPartnerSyncData
                {
                    SapCardCode = eventMessage.BusinessPartner?.CardCode,
                    ZohoAccountId = newAccountId,
                    U_ZOHO_ID = eventMessage.BusinessPartner?.U_ZOHO_ID,
                    IsSuccessful = true
                });
        }

        private async Task UpdateZohoWithSapCardCode(BusinessPartnerSyncData syncData)
        {
            try
            {
                // Verificar si ya existe en zoho el SAP_Business_Partner_Code
                _logger.LogWarning("UpdateZohoWithSapCardCode - BusinessPartnerSyncData send by SAP: {syncData}", syncData.ToJsonNull());

                ZohoAccount existingAccount = await _businessPartnerToZohoHandler.GetAccountAsync(syncData.U_ZOHO_ID!);

                _logger.LogWarning("UpdateZohoWithSapCardCode - BusinessPartnerSyncData recive existingAccount : {existingAccount}", existingAccount.ToJsonNull());

                if (existingAccount != null)
                {
                    _logger.LogWarning("UpdateZohoWithSapCardCode - Account already exists: accountId: {accountId}", existingAccount.id);

                    if (string.IsNullOrEmpty(existingAccount.SAP_Business_Partner_Code))
                    {
                        // Buscar la cuenta por U_ZOHO_ID y actualizar con el SAP_Business_Partner_Code
                        var success = await _businessPartnerToZohoHandler
                            .UpdateZohoAccountWithSapCardCodeAsync(existingAccount, syncData.SapCardCode!);

                        if (success)
                        {
                            _logger.LogInformation(
                                "UpdateZohoWithSapCardCode - Updated ZOHO Account {ZohoId} with SAP CardCode {CardCode}",
                                syncData.U_ZOHO_ID, syncData.SapCardCode);
                        }
                        else
                        {
                            _logger.LogError("UpdateZohoWithSapCardCode - Failed to update ZOHO Account with SAP CardCode");
                        }
                        return;
                    }

                }
                else
                {
                    _logger.LogInformation(
                        "UpdateZohoWithSapCardCode - Updated ZOHO Account, not exist {ZohoId} with SAP CardCode {CardCode}",
                        syncData.U_ZOHO_ID, syncData.SapCardCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateZohoWithSapCardCode - Failed to update ZOHO with SAP CardCode");
            }
        }

        private async Task HandleBusinessPartnerUpdatedAsync(BusinessPartnerEvent eventMessage)
        {
            _logger.LogInformation("Handling BusinessPartnerUpdated event for: {CardCode}",
                eventMessage.BusinessPartner?.CardCode);

            // Verificar si existe
            ZohoAccount account = await _businessPartnerToZohoHandler.BusinessPartnerExistsAsync(eventMessage.BusinessPartner?.CardCode!);

            if (account == null)
            {
                _logger.LogWarning("Business partner does not exist, creating instead: {CardCode}",
                    eventMessage.BusinessPartner?.CardCode);

                // Si no existe, crear en lugar de actualizar
                //await HandleBusinessPartnerCreatedAsync(eventMessage);
                return;
            }

            // Actualizar en zoho
            var success = await _businessPartnerToZohoHandler.UpdateBusinessPartnerAsync(account.id, eventMessage.BusinessPartner!);

            if (!success)
            {
                throw new Exception($"Failed to update business partner: {eventMessage.BusinessPartner!.CardCode}");
            }

            _logger.LogInformation("Business partner updated successfully: {CardCode}",
                eventMessage.BusinessPartner!.CardCode);
        }

        private async Task SendConfirmationEvent(Guid? originalCorrelationId, 
                                                    string sourceSystem,
                                                    string targetSystem, 
                                                    BusinessPartnerSyncData syncData)
        {
            var confirmationEvent = new BusinessPartnerConfirmationEvent
            {
                EventType = "BusinessPartnerConfirmed",
                OriginalCorrelationId = originalCorrelationId?.ToString(),
                SourceSystem = sourceSystem,
                TargetSystem = targetSystem,
                SyncData = syncData,
                Timestamp = DateTime.UtcNow,
                CorrelationId = Guid.NewGuid()
            };

            await _publishEndpoint.Publish<BusinessPartnerConfirmationEvent>(confirmationEvent);

            _logger.LogInformation("Sent confirmation event to {TargetSystem}. Success: {Success}",
                targetSystem, syncData.IsSuccessful);
        }

        public void Dispose()
        {

        }
    }

}
