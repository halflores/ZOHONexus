using MassTransit;
using Microsoft.Extensions.Logging;
using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Transit.Publishers.Interface;
using Transit.Contracts.Events;
using Utils.Helper;

namespace ZOHONexus.Transit.Publishers.Implementation
{
    public class SalesOrderEventPublisher : ISalesOrderEventPublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IBusControl _busControl;
        private readonly ILogger<SalesOrderEventPublisher> _logger;
        public SalesOrderEventPublisher(IPublishEndpoint publishEndpoint,
                                        IBusControl busControl,
                                        ILogger<SalesOrderEventPublisher> logger)
        {
            _publishEndpoint = publishEndpoint;
            _busControl = busControl;
            _logger = logger;
        }

        public async Task PublishSalesOrderCreatedAsync(ZohoSalesOrder payload, int empID)
        {
           

            var correlationId = Guid.NewGuid();

            try
            {
                _logger.LogInformation($"?? Preparando SalesOrderEvent para ZOHO ID: {payload.Id}");

                // Extraer información del payload
                int grupo = Convert.ToInt32(payload.SAP_Grupo!.Substring(0, payload.SAP_Grupo!.IndexOf('-')).Trim());
                int tpoDocumento = Convert.ToInt32(payload.SAP_Tipo_Documento!.Substring(0, payload.SAP_Tipo_Documento!.IndexOf('-')).Trim());
                string whsCode = payload.SAP_WhsCode!.Substring(0, payload.SAP_WhsCode!.IndexOf(':')).Trim();
                string CostingCode = string.Empty;
                string CostingCode2 = string.Empty;
                string CostingCode3 = string.Empty;
                string freeText = string.Empty;

                // Configurar según el grupo
                if (grupo == 103)
                {
                    CostingCode = "COR";
                    CostingCode2 = "SC";
                    CostingCode3 = "CORP";
                    freeText = "CREDITO";
                }
                else
                {
                    CostingCode = "RET";
                    CostingCode2 = "SC";
                    CostingCode3 = "TIE";
                    freeText = "CONTADO";
                }

                // Crear el documento
                MdoDocument document = new MdoDocument
                {
                    DocType = "dDocument_Items",
                    DocDate = DateTime.Now,
                    DocDueDate = DateTime.Now,
                    TaxDate = DateTime.Now,
                    CardCode = payload.SAP_Business_Partner_Code,
                    SalesPersonCode = empID,
                    U_ZOHO_ID = payload.Id,
                    Comments = "Orden de venta creada desde ZOHO",
                };

                // Crear las líneas del documento
                List<MdoDocumentLine> documentLines = new List<MdoDocumentLine>();
                int lineNum = 1;

                foreach (var item in payload.OrderedItems)
                {
                    documentLines.Add(new MdoDocumentLine
                    {
                        LineNum = lineNum,
                        ItemCode = item.ProductName!.ProductCode,
                        Quantity = (double)item.Quantity,
                        UoMEntry = string.IsNullOrEmpty(item.SAP_UomEntry) ? -1 : Convert.ToInt32(item.SAP_UomEntry),
                        Price = (double)item.ListPrice,
                        Discount = (double)item.Discount,
                        TaxCode = "IVA",
                        WhsCode = whsCode,
                        FreeText = freeText,
                        CostingCode = CostingCode,
                        CostingCode2 = CostingCode2,
                        CostingCode3 = CostingCode3
                    });
                    lineNum++;
                }

                document.DocumentLines = documentLines;

                // Crear el evento
                var eventMessage = new SalesOrderEvent
                {
                    EventType = "SalesOrderCreated",
                    Document = document,
                    Timestamp = DateTime.UtcNow,
                    Source = "Raven",
                    CorrelationId = correlationId
                };

                _logger.LogInformation($"?? Publicando SalesOrderEvent a RabbitMQ...");
                _logger.LogInformation($"?? CorrelationId: {correlationId}");
                _logger.LogInformation($"?? CardCode: {document.CardCode}");
                _logger.LogInformation($"?? Lines: {documentLines.Count}");
                _logger.LogDebug($"?? Event payload: {eventMessage.ToJsonNull()}");

                // Publicar el evento a RabbitMQ
                await _publishEndpoint.Publish<SalesOrderEvent>(eventMessage);

                _logger.LogInformation($"? SalesOrderEvent published successfully!");
                _logger.LogInformation($"   CorrelationId: {correlationId}");
                _logger.LogInformation($"   ZOHO ID: {payload.Id}");
                _logger.LogInformation($"   CardCode: {document.CardCode}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Error publishing SalesOrderEvent");
                _logger.LogError($"   CorrelationId: {correlationId}");
                _logger.LogError($"   ZOHO ID: {payload.Id}");
                throw;
            }
        }


    }


}
