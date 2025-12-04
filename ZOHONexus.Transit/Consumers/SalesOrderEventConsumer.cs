using MassTransit;
using Microsoft.Extensions.Logging;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using ZOHONexus.Transit.Repository.Interface;
using Transit.Contracts.Events;
using Utils.Helper;

namespace ZOHONexus.Transit.Consumers
{
    public class SalesOrderEventConsumer:
        IConsumer<SalesOrderConfirmationEvent>
    {
        private readonly ISalesOrderHandler _salesOrderHandler;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<SalesOrderEventConsumer> _logger;

        public SalesOrderEventConsumer(ISalesOrderHandler salesOrderHandler,
                                                IPublishEndpoint publishEndpoint,
                                                ILogger<SalesOrderEventConsumer> logger)
        {
            _salesOrderHandler = salesOrderHandler;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        // Consume confirmaciones desde SAP para Orden de Venta
        public async Task Consume(ConsumeContext<SalesOrderConfirmationEvent> context)
        {
            var confirmation = context.Message;

            if (confirmation.TargetSystem != "ZOHO")
                return; // No es para nosotros

            _logger.LogInformation(
                "Processing confirmation from SAP. CorrelationId: {CorrelationId}, Success: {Success}, message {message}",
                confirmation.OriginalCorrelationId, confirmation.SyncData!.IsSuccessful, context.Message);

            if (confirmation.SyncData.IsSuccessful)
            {
                // Actualizar ZOHO con la respuesta de SAP
                await UpdateZohoWithSapDocEntry(confirmation.SyncData);
            }
            else
            {
                _logger.LogError("SAP failed to process Sales Order: {Error}",
                    confirmation.SyncData.ResponseContent);
            }
        }

        private async Task UpdateZohoWithSapDocEntry(SalesOrderSyncData syncData)
        {
            try
            {
                // Verificar si ya existe en zoho la Orden de venta en ZOHO
                _logger.LogWarning("SalesOrderSyncData send by SAP: {syncData}", syncData.ToJsonNull());

                ZohoSalesOrder existingSalesOrder = await _salesOrderHandler.GetSalesOrderAsync(syncData.U_ZOHO_ID!);

                _logger.LogWarning("SalesOrderSyncData recive existingSalesOrder : {existingSalesOrder}", existingSalesOrder.ToJsonNull());

                if (existingSalesOrder != null)
                {
                    _logger.LogWarning("Sales Order already exists");

                    if (string.IsNullOrEmpty(existingSalesOrder.SAP_DocEntry))
                    {
                        existingSalesOrder.SAP_DocEntry = syncData.DocEntry?.ToString();
                        //existingSalesOrder.SAP_Response = existingSalesOrder.SAP_Response!.Trim() + Environment.NewLine + syncData.ResponseContent;

                        existingSalesOrder.SAP_Response = string.IsNullOrEmpty(existingSalesOrder.SAP_Response)
                                                            ? syncData.ResponseContent
                                                            : existingSalesOrder.SAP_Response.Trim() + Environment.NewLine + syncData.ResponseContent;

                        // Actualizar ZOHO con el de SAP
                        string success = await _salesOrderHandler
                            .UpdateSalesOrderAsync(syncData.U_ZOHO_ID!, existingSalesOrder);

                        if (!string.IsNullOrEmpty(success))
                        {
                            _logger.LogInformation(
                                "UpdateZohoWithSapDocEntry - Updated ZOHO Sales Order {ZohoId} with SAP DocEntry {DocEntry}",
                                syncData.U_ZOHO_ID, syncData.DocEntry);
                        }
                        else
                        {
                            _logger.LogError("UpdateZohoWithSapDocEntry - Failed to update ZOHO Sales Order with SAP DocEntry");
                        }
                        return;
                    }

                }
                else
                {
                    _logger.LogInformation(
                        "UpdateZohoWithSapDocEntry - Updated ZOHO Sales Order, not exist {ZohoId} with SAP DocEntry {DocEntry}",
                        syncData.U_ZOHO_ID, syncData.DocEntry);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateZohoWithSapDocEntry - Failed to update ZOHO with SAP DocEntry");
            }
        }

    }
}
