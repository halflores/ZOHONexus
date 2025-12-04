using MassTransit;
using Microsoft.Extensions.Logging;
//using ZOHONexus.Transit.Repository.Interface;
using ZOHONexus.Infraestructure.Model.ZOHO;
using Utils.Helper;
using Transit.Contracts.Events;
using ZOHONexus.Infraestructure.Repository.Interfaz;
//using static MassTransit.Monitoring.Performance.BuiltInCounters;

namespace ZOHONexus.Transit.Consumers
{
    public class ItemEventConsumer:
            IConsumer<ItemEvent>
    {
        private readonly IProductsHandler _productsToZohoHandler;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<ItemEventConsumer> _logger;

        public ItemEventConsumer(IProductsHandler productsToZohoHandler,
                                                IPublishEndpoint publishEndpoint,
                                                ILogger<ItemEventConsumer> logger)
        {
            _productsToZohoHandler = productsToZohoHandler;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<ItemEvent> context)
        {
            _logger.LogInformation("=== CONSUMER ItemEventConsumer DEBUG INFO ===");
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
            var itemEvent = envelope;

            _logger.LogInformation(
                "Processing Item event. MessageId: {MessageId}, Action: {Action}, BusinessPartnerCode: {Code}",
                messageId, itemEvent!.EventType, itemEvent.SIXTY_OUTBOX_ITEMS!.U_ItemCode);

            try
            {
                await ProcessBusinessPartnerEventAsync(itemEvent!, context.CorrelationId);

                _logger.LogInformation(
                    "ItemEvent event processed successfully. MessageId: {MessageId}",
                    messageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error processing ItemEvent event. MessageId: {MessageId}, ItemCode: {Code}",
                    messageId, itemEvent!.SIXTY_OUTBOX_ITEMS!.U_ItemCode);

                // Enviar confirmación de error
                //await SendConfirmationEvent(context.CorrelationId, "SAP", "ZOHO",
                //    new BusinessPartnerSyncData
                //    {
                //        SapCardCode = envelope.BusinessPartner?.CardCode,
                //        IsSuccessful = false,
                //        ErrorMessage = ex.Message
                //    });

                throw;
            }
        }
        private async Task ProcessBusinessPartnerEventAsync(ItemEvent message, Guid? correlationId)
        {
            _logger.LogInformation("Processing message: {Message}", message);

            if (message == null)
            {
                throw new ArgumentException("Invalid message format");
            }

            switch (message.EventType)
            {
                case "CREATE":
                    await HandleItemCreatedFromSapAsync(message, correlationId);
                    break;

                case "UPDATE":
                    await HandleItemUpdatedAsync(message, correlationId);
                    break;

                default:
                    _logger.LogWarning("Unknown event type: {EventType}", message.EventType);
                    break;
            }
        }

        private async Task HandleItemCreatedFromSapAsync(ItemEvent eventMessage, Guid? correlationId)
        {
            _logger.LogInformation("Handling ItemCreated event for ItemCode: {ItemCode} and salesUnit: {SalesUnit} ",
                eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode, eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit);

            try
            {
                // Verificar si ya existe
                ZohoProduct existingProduct = await _productsToZohoHandler
                                                        .GetProductByItemCodeAsync(eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode!, 
                                                                                    eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit!);

                if (!(existingProduct == null))
                {
                    _logger.LogWarning("Product already exists ItemCode: {ItemCode}. Product: {existingProduct}",
                        eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode, existingProduct.ToJsonNull());
                    return;
                }

                ZohoProduct product = new ZohoProduct()
                {
                    ProductCode = eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode,
                    ProductName = eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemName!,
                    SAP_UomCode = eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit,
                };

                // Crear en ZOHO
                string newProductId = await _productsToZohoHandler.CreateProductAsync(product);

                if (string.IsNullOrEmpty(newProductId))
                {
                    throw new Exception($"Failed to create product in ZOHO: {eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode}");
                }

                _logger.LogInformation("Product created in ZOHO: {newProductId}", newProductId);

                // Enviar confirmación a SAP con el newProductId generado
                // source: ZOHO, target: SAP
                //await SendConfirmationEvent(correlationId, "ZOHO", "SAP",
                //    new BusinessPartnerSyncData
                //    {
                //        SapCardCode = eventMessage.BusinessPartner?.CardCode,
                //        ZohoAccountId = newAccountId,
                //        U_ZOHO_ID = eventMessage.BusinessPartner?.U_ZOHO_ID,
                //        IsSuccessful = true
                //    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error processing HandleItemCreatedFromSapAsync. ItemCode: {Code}",
                    eventMessage!.SIXTY_OUTBOX_ITEMS!.U_ItemCode);
                throw;
            }
            
        }

        //private async Task UpdateZohoWithSapItemCode(BusinessPartnerSyncData syncData)
        //{
        //    try
        //    {
        //        // Verificar si ya existe en zoho el SAP_Business_Partner_Code
        //        _logger.LogWarning("UpdateZohoWithSapCardCode - BusinessPartnerSyncData send by SAP: {syncData}", syncData.ToJsonNull());

        //        ZohoAccount existingAccount = await _businessPartnerToZohoHandler.GetAccountAsync(syncData.U_ZOHO_ID!);

        //        _logger.LogWarning("UpdateZohoWithSapCardCode - BusinessPartnerSyncData recive existingAccount : {existingAccount}", existingAccount.ToJsonNull());

        //        if (existingAccount != null)
        //        {
        //            _logger.LogWarning("UpdateZohoWithSapCardCode - Account already exists: accountId: {accountId}", existingAccount.id);

        //            if (string.IsNullOrEmpty(existingAccount.SAP_Business_Partner_Code))
        //            {
        //                // Buscar la cuenta por U_ZOHO_ID y actualizar con el SAP_Business_Partner_Code
        //                var success = await _businessPartnerToZohoHandler
        //                    .UpdateZohoAccountWithSapCardCodeAsync(existingAccount, syncData.SapCardCode!);

        //                if (success)
        //                {
        //                    _logger.LogInformation(
        //                        "UpdateZohoWithSapCardCode - Updated ZOHO Account {ZohoId} with SAP CardCode {CardCode}",
        //                        syncData.U_ZOHO_ID, syncData.SapCardCode);
        //                }
        //                else
        //                {
        //                    _logger.LogError("UpdateZohoWithSapCardCode - Failed to update ZOHO Account with SAP CardCode");
        //                }
        //                return;
        //            }

        //        }
        //        else
        //        {
        //            _logger.LogInformation(
        //                "UpdateZohoWithSapCardCode - Updated ZOHO Account, not exist {ZohoId} with SAP CardCode {CardCode}",
        //                syncData.U_ZOHO_ID, syncData.SapCardCode);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "UpdateZohoWithSapCardCode - Failed to update ZOHO with SAP CardCode");
        //    }
        //}

        private async Task HandleItemUpdatedAsync(ItemEvent eventMessage, Guid? correlationId)
        {
            _logger.LogInformation("Handling ItemUpdated event for ItemCode: {ItemCode} and SalesUnit: {SaleUnit}",
                eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode, eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit);

            try
            {
                // Verificar si existe
                ZohoProduct product = await _productsToZohoHandler
                                                .GetProductByItemCodeAsync(eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode!,
                                                                            eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit!);

                if (product == null)
                {
                    _logger.LogWarning("Item does not exist, creating instead for ItemCode: {ItemCode} and SalesUnit: {SaleUnit}",
                        eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode, eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit);

                    // Si no existe, crear en lugar de actualizar
                    await HandleItemCreatedFromSapAsync(eventMessage, correlationId);
                    return;
                }

                product.ProductName = eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemName!;
                product.SAP_UomCode = eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit;

                // Actualizar en zoho
                var success = await _productsToZohoHandler.UpdateProductAsync(product.Id!, product);

                if (string.IsNullOrEmpty(success))
                {
                    throw new Exception($"Failed to update item: {eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode!}");
                }

                _logger.LogInformation("Item updated successfully. ItemCode: {ItemCode} and SalesUnit: {SaleUnit}",
                    eventMessage.SIXTY_OUTBOX_ITEMS?.U_ItemCode!, eventMessage.SIXTY_OUTBOX_ITEMS?.U_SalesUnit!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error processing HandleItemUpdatedAsync. ItemCode: {ItemCode} and SalesUnit: {SaleUnit}",
                    eventMessage!.SIXTY_OUTBOX_ITEMS!.U_ItemCode, eventMessage!.SIXTY_OUTBOX_ITEMS!.U_SalesUnit);
                throw;
            }

        }

        //private async Task SendConfirmationEvent(Guid? originalCorrelationId,
        //                                            string sourceSystem,
        //                                            string targetSystem,
        //                                            BusinessPartnerSyncData syncData)
        //{
        //    var confirmationEvent = new BusinessPartnerConfirmationEvent
        //    {
        //        EventType = "BusinessPartnerConfirmed",
        //        OriginalCorrelationId = originalCorrelationId?.ToString(),
        //        SourceSystem = sourceSystem,
        //        TargetSystem = targetSystem,
        //        SyncData = syncData,
        //        Timestamp = DateTime.UtcNow,
        //        CorrelationId = Guid.NewGuid()
        //    };

        //    await _publishEndpoint.Publish<BusinessPartnerConfirmationEvent>(confirmationEvent);

        //    _logger.LogInformation("Sent confirmation event to {TargetSystem}. Success: {Success}",
        //        targetSystem, syncData.IsSuccessful);
        //}

    }
}
