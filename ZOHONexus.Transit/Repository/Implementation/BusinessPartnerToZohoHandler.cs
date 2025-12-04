using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using ZOHONexus.Transit.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Transit.Repository.Implementation
{
    public class BusinessPartnerToZohoHandler : IBusinessPartnerToZohoHandler
    {
        private readonly ILogger<BusinessPartnerToZohoHandler> _logger;
        private readonly IAccountHandler _accountHandler;
        private readonly IMapper _mapper;
        public BusinessPartnerToZohoHandler(ILogger<BusinessPartnerToZohoHandler> logger,
                                            IMapper mapper,
                                            IAccountHandler accountHandler)
        {
            _logger = logger;
            _mapper = mapper;
            _accountHandler = accountHandler;
        }

        public async Task<string> CreateBusinessPartnerAsync(MdoBusinessPartners businessPartner)
        {
            try
            {
                _logger.LogInformation($"Creating account in Zoho: {businessPartner.CardCode}");
                
                ZohoAccount zohoAccount = new ZohoAccount()
                {
                    Account_Name = businessPartner.CardName,
                    SAP_Business_Partner_Code = businessPartner.CardCode,
                    Phone = businessPartner.Cellular,
                };

                var accountId = await _accountHandler.CreateAccountAsync(zohoAccount);
                _logger.LogInformation($"Business partner created successfully: {businessPartner.CardCode}");
                return accountId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating business partner: {businessPartner.CardCode}");
                return string.Empty;
            }
        }

        public async Task<bool> UpdateBusinessPartnerAsync(string accountId, MdoBusinessPartners businessPartner)
        {
            try
            {
                _logger.LogInformation($"Updating business partner in Zoho: {businessPartner.CardCode}");

                // Aquí la lógica específica para actualizar en Zoho
                ZohoAccount zohoAccount = new ZohoAccount()
                {
                    Account_Name = businessPartner.CardName,
                    SAP_Business_Partner_Code = businessPartner.CardCode,
                    Phone = businessPartner.Cellular,
                };
                await _accountHandler.UpdateAccountAsync(accountId, zohoAccount);

                _logger.LogInformation($"Business partner updated successfully: {businessPartner.CardCode}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating business partner: {businessPartner.CardCode}");
                return false;
            }
        }

        public async Task<bool> UpdateZohoAccountWithSapCardCodeAsync(ZohoAccount account, string cardCode)
        {
            try
            {
                _logger.LogInformation($"Updating Zoho with BP cardCode : {cardCode}");

                // Aquí la lógica específica para actualizar en Zoho
                //ZohoAccount zohoAccount = new ZohoAccount()
                //{
                //    Account_Name = account.Account_Name, // Aquí tienes que asignar el nombre es necesario
                //    SAP_Business_Partner_Code = cardCode,
                //};

                account.SAP_Business_Partner_Code = cardCode;
                await _accountHandler.UpdateAccountAsync(account.id, account);

                _logger.LogInformation($"Business partner updated successfully: {cardCode}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating business partner: {cardCode}");
                return false;
            }
        }

        public async Task<ZohoAccount> BusinessPartnerExistsAsync(string bpCardCode)
        {
            try
            {
                // Aquí la lógica para verificar si existe en Zoho
                ZohoAccount existingAccount = await _accountHandler.GetAccountByBusinessPartnerCodeAsync(bpCardCode);

                // Fix: Check if the SAP_Business_Partner_Code property of the ZohoAccount object is not null or empty
                return existingAccount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking business partner existence: {bpCardCode}");
                return null!;
            }
        }

        public async Task<ZohoAccount> GetAccountAsync(string accountId)
        {
            try
            {
                _logger.LogInformation($"Retrieving account from Zoho: {accountId}");

                ZohoAccount? account = await _accountHandler.GetAccountAsync(accountId);
                if (account == null)
                {
                    _logger.LogWarning($"No account found with ID: {accountId}");
                }
                return account!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving account: {accountId}");
                return null!;
            }   
        }
    }
}
