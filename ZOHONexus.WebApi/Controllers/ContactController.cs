using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Model.ZOHO;
using ZOHONexus.Infraestructure.Repository.Implementation;
using ZOHONexus.Infraestructure.Repository.Interfaz;

namespace ZOHONexus.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly IAccountHandler _accountHandler;
        private readonly IContactsHandler _contactsHandler;
        private readonly ILogger<ContactController> _logger;

        public ContactController(IAccountHandler accountHandler,
                                    IContactsHandler contactsHandler,
                                    ILogger<ContactController> logger)
        {
            _accountHandler = accountHandler;
            _contactsHandler = contactsHandler;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetAllContactsAsync")]
        public async Task<IActionResult> GetAllContactsAsync()
        {
            try
            {
                List<ZohoContacts> result = await _contactsHandler.GetAllContactsAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllContactsAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }

        [HttpGet]
        [Route("GetContactAsync({contactId})")]
        public async Task<IActionResult> GetContactAsync(string contactId)
        {
            try
            {
                ZohoContacts result = await _contactsHandler.GetContactAsync(contactId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetContactAsync");
                throw new Exception("—Bien, Houston, hemos tenido un problema aquí.");
            }
        }
    }
}
