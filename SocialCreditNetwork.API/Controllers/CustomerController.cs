using Microsoft.AspNetCore.Mvc;
using SocialCreditNetwork.Entity.Entity;
using SocialCreditNetworkCommonNuget.src.Https;

namespace SocialCreditNetwork.API.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class CustomerController : ControllerBase
        {
            private readonly SocialCreditNetworkCommonNuget.src.Https.IBaseClient _baseClient;
            public CustomerController(IBaseClient baseClient)
            {
                _baseClient = baseClient;
            }
            /// <summary>
            /// Customers
            /// </summary>
            /// <returns></returns>
            [HttpGet("GetCustomerAsync")]
            public async Task<List<Customer>> GetCustomersAsync()
            {
                return await _baseClient.GetAsync<List<Customer>>("CustomerApi", "Customer", "GetCustomer");
            }
        }
}
