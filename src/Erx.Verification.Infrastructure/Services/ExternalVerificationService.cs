using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Infrastructure.DataTransferObjects;
using Erx.Verification.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Serilog;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Erx.Verification.Infrastructure.Services
{
    internal class ExternalVerificationService : IExternalVerificationService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger _logger;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly DopaOptions _dopaOptions;

        public ExternalVerificationService(
            IHttpClientFactory httpClientFactory,
            ILogger logger,
            IJsonSerializer jsonSerializer,
            IOptions<DopaOptions> dopaOptions)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _jsonSerializer = jsonSerializer;
            _dopaOptions = dopaOptions.Value;
        }

        public async Task<ExternalVerificationResponse> DopaAsync(ExternalVerificationRequest request)
        {
            if (_dopaOptions.IsBypass)
            {
                return new ExternalVerificationResponse
                {
                    IsValid = true,
                    IsError = false,
                    Description = "สถานะปกติ"
                };
            }

            using var httpClient = _httpClientFactory.CreateClient("Dopa");
            var body = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                       "<soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\">" +
                       "<soap12:Body>" +
                       "<CheckCardByLaser xmlns=\"http://tempuri.org/\">" +
                       $"<PID>{request.NationalIdCardNumber}</PID>" +
                       $"<FirstName>{request.FirstName}</FirstName>" +
                       $"<LastName>{request.LastName}</LastName>" +
                       $"<BirthDay>{request.DateOfBirth!.Value.AddYears(543):yyyyMMdd}</BirthDay>" +
                       $"<Laser>{request.LaserId}</Laser>" +
                       "</CheckCardByLaser>" +
                       "</soap12:Body>" +
                       "</soap12:Envelope>";
            _logger
                .ForContext("Request", request, true)
                .ForContext("Body", body)
                .Information("DOPA Request");

            const string url = "checkcardstatus/checkcardservice.asmx";
            var stringContent = new StringContent(body);
            stringContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/soap+xml; charset=utf-8");
            using var response = await httpClient.PostAsync(url, stringContent);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return new ExternalVerificationResponse
                {
                    ErrorMessage = response.StatusCode == HttpStatusCode.Forbidden ? "Invalid IP address" : content,
                    IsError = true,
                    IsValid = false
                };
            }

            var envelope = DeserializeXml<Envelope>(content);
            var result = envelope?.Body?.CheckCardByLaserResponse?.CheckCardByLaserResult;
            return result is null
            ? new ExternalVerificationResponse
            {
                ErrorMessage = "No result",
                IsError = true
            }
            : new ExternalVerificationResponse
            {
                IsValid = result.Code == 0,
                IsError = result.IsError,
                ErrorMessage = result.ErrorMessage,
                Description = result.Desc
            };
        }

        private static T DeserializeXml<T>(string xml)
        {
            try
            {
                var xmlSerializer = new XmlSerializer(typeof(T));
                using var reader = new StringReader(xml);
                return (T)xmlSerializer.Deserialize(reader);
            }
            catch
            {
                return default;
            }
        }

        public async Task<ExternalVerificationResponse> LedAsync(ExternalVerificationRequest request)
        {
            using var httpClient = _httpClientFactory.CreateClient("Led");
            var url = httpClient.BaseAddress +
                      $"?firstName={request.FirstName}" +
                      $"&lastName={request.LastName}" +
                      $"&citizenId={request.NationalIdCardNumber}";
            using var response = await httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return new ExternalVerificationResponse
                {
                    ErrorMessage = content,
                    IsError = true,
                    IsValid = false
                };
            }

            var result = _jsonSerializer.Deserialize<LedRawResponse>(content);
            return result is null
                ? new ExternalVerificationResponse
                {
                    ErrorMessage = "No result",
                    IsError = true
                }
                : new ExternalVerificationResponse
                {
                    IsError = false,
                    IsValid = !result.IsLedBlacklist
                };
        }

        public async Task<ExternalVerificationResponse> ComplyAdvantageAsync(ExternalVerificationRequest request)
        {
            var obj = new
            {
                client_ref = request.ApplicationId,
                fuzziness = 0.2M,
                filters = new
                {
                    birth_year = request.DateOfBirth?.Year
                },
                search_term = new
                {
                    first_name = request.FirstName,
                    middle_names = request.MiddleName,
                    last_name = request.LastName
                }
            };
            var json = _jsonSerializer.Serialize(obj);
            using var httpClient = _httpClientFactory.CreateClient("ComplyAdvantage");
            using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await httpClient.PostAsync("searches", stringContent);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return new ExternalVerificationResponse
                {
                    ErrorMessage = content,
                    IsError = true,
                    IsValid = false
                };
            }

            var result = _jsonSerializer.Deserialize<ComplyAdvantageResponse<ComplyAdvantageResponseContent>>(content);
            return result is null
                ? new ExternalVerificationResponse
                {
                    ErrorMessage = "No result",
                    IsError = true
                }
                : new ExternalVerificationResponse
                {
                    IsError = result.Status == "failure",
                    IsValid = result.Content?.Data?.MatchStatus == "no_match",
                    Description = $"{result.Content?.Data?.MatchStatus} - {result.Message}"
                };
        }

        public async Task<ExternalVerificationResponse> AmloAsync(ExternalVerificationRequest request)
        {
            using var httpClient = _httpClientFactory.CreateClient("Amlo");
            var obj = new
            {
                firstName = request.FirstName,
                lastName = request.LastName,
                personalId = request.NationalIdCardNumber,
                passportNo = request.PassportNo
            };
            var json = _jsonSerializer.Serialize(obj);
            using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await httpClient.PostAsync("amlo/v1", stringContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = _jsonSerializer.Deserialize<Dictionary<string, bool>>(content);
            var invalidReports = result.Where(e => e.Value).ToList();

            return new ExternalVerificationResponse
            {
                IsError = !response.IsSuccessStatusCode,
                IsValid = response.IsSuccessStatusCode && !invalidReports.Any(),
                Description = string.Join(",", invalidReports.Select(e => e.Key)),
                ErrorMessage = string.Join(",", invalidReports.Select(e => e.Key))
            };
        }
    }
}
