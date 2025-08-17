using Erx.Verification.Application.Interfaces;
using System.Net.Http;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class SecService : ISecService
    {
        private readonly IHttpClientFactory _clientFactory;

        public SecService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task UpdateCustomerDataAsync(string investorId)
        {
            await SendRequestAsync(investorId, "/1.1/customerdata/queue/update");
        }

        public async Task UpdateIdentityAsync(string investorId)
        {
            await SendRequestAsync(investorId, "/1.1/identification/queue/update");
        }

        private async Task<bool> SendRequestAsync(string id, string endpoint)
        {
            var url = $"{endpoint}?id={id}";
            using var client = _clientFactory.CreateClient("Sec");
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            using var response = await client.SendAsync(request);
            return true;
        }
    }
}
