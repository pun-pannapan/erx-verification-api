using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_1
{
    [ApiController]
    [ApiVersion("1.1")]
    [Route("v/{version:apiVersion}/[controller]")]
    public class IpController : ControllerBase
    {
        private readonly IHttpClientFactory _factory;

        public IpController(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        [HttpGet]
        public async Task<IActionResult> GetIpAddressAsync(CancellationToken cancellationToken)
        {
            using var client = _factory.CreateClient("Ip");
            using var response = await client.GetAsync("?format=json", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var obj = JsonSerializer.Deserialize<object>(content);
            return Ok(obj);
        }
    }
}
