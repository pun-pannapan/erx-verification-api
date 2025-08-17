using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Infrastructure.DataTransferObjects;
using Erx.Verification.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class MatiService : IMatiService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ICache _cache;
        private readonly MatiOptions _options;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger _logger;

        public MatiService(
            IHttpClientFactory clientFactory,
            ICache cache,
            IOptions<MatiOptions> options,
            IJsonSerializer jsonSerializer,
            IHttpContextAccessor httpContextAccessor,
            ILogger logger)
        {
            _clientFactory = clientFactory;
            _cache = cache;
            _jsonSerializer = jsonSerializer;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _options = options.Value;
        }

        public async Task<string> CreateVerificationAsync(string investorId, string applicationId, string matiReferenceId, bool isForceNew = false)
        {
            var key = $"{nameof(MatiService)}.{nameof(CreateVerificationAsync)}.{investorId}";
            if (!isForceNew && await _cache.KeyExistsAsync(key))
            {
                var mati = await _cache.GetRecordAsync<MatiVerificationResponse>(key);
                return mati.Identity;
            }

            var token = await GetTokenAsync();
            var metaData = new Dictionary<string, string>
            {
                { "environment", _options.Environment },
                { "investorId", investorId },
                { "applicationId", applicationId },
                { "matiRefId", matiReferenceId }
            };
            var metadata = _jsonSerializer.Serialize(new { metadata = metaData });

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.Endpoint}/v2/verifications")
            {
                Headers =
                {
                    Authorization = new AuthenticationHeaderValue("Bearer", token),
                    Accept = { MediaTypeWithQualityHeaderValue.Parse("application/json") }
                },
                Content = new StringContent(metadata, Encoding.UTF8, "application/json")
            };
            using var response = await _clientFactory.CreateClient("Mati").SendAsync(request);
            if (!response.IsSuccessStatusCode)
                response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var content = _jsonSerializer.Deserialize<MatiVerificationResponse>(json);
            // mati verification id will expire in 30 minutes
            await _cache.SetRecordAsync(key, content, TimeSpan.FromMinutes(25));
            return content.Identity;
        }

        public async Task<MatiUploadContentResult> UploadDocument(string verificationId, MatiVerificationContent contents, bool isForceNew = false)
        {
            try
            {
                var token = await GetTokenAsync();
                using var form = await CreateVerificationDocumentContentAsync(contents);
                using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.Endpoint}/v2/identities/{verificationId}/send-input")
                {
                    Headers =
                {
                    Authorization = new AuthenticationHeaderValue("Bearer", token),
                },
                    Content = form
                };
                using var response = await _clientFactory.CreateClient("Mati").SendAsync(request);
                var json = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    _logger
                        .ForContext("Status Code", response.StatusCode)
                        .ForContext("Response", json, true)
                        .Error("External identity verification failed");
                    throw new MatiContentException("External identity verification failed, please try again");
                }
                var results = _jsonSerializer.Deserialize<List<SendInputResponse>>(json);
                var result = results.FirstOrDefault();
                if (result is null)
                {
                    throw new MatiContentException("Result not available");
                }

                return new MatiUploadContentResult
                {
                    IsSucceeded = result.IsSucceeded,
                    Code = result.Error?.Code,
                    Details = result.Error?.Details,
                    Type = result.Error?.Type
                };
            }
            catch (Exception e)
            {
                _logger.ForContext("Content", contents, true).Error(e, "Mati upload content error");
                throw;
            }
        }

        public bool IsValidRequest(string data)
        {
            if (!_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("X-Signature", out var signature) ||
                string.IsNullOrWhiteSpace(signature.ToString()) ||
                string.IsNullOrWhiteSpace(data))
                return default;

            var stringBuilder = new StringBuilder();
            using var hasher = new HMACSHA256(Encoding.UTF8.GetBytes(_options.MerchantSecret));
            var hashValue = hasher.ComputeHash(Encoding.UTF8.GetBytes(data));
            foreach (var b in hashValue)
            {
                stringBuilder.Append(b.ToString("X2", CultureInfo.InvariantCulture));
            }
            return string.Equals(stringBuilder.ToString(), signature.ToString(), StringComparison.InvariantCultureIgnoreCase);
        }

        public async Task<bool> RelayMessageAsync(string data)
        {
            if (!_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("X-Signature", out var signature) ||
                string.IsNullOrWhiteSpace(signature.ToString()) ||
                string.IsNullOrWhiteSpace(data) ||
                string.IsNullOrWhiteSpace(_options.RelayMessageUrl))
                return false;

            var content = new StringContent(data, Encoding.UTF8, "application/json")
            {
                Headers = { { "X-Signature", signature.ToString() } }
            };
            using var response = await _clientFactory.CreateClient().PostAsync(_options.RelayMessageUrl, content);
            var body = await response.Content.ReadAsStringAsync();
            return response.IsSuccessStatusCode;
        }

        private async Task<string> GetTokenAsync()
        {
            var key = $"{nameof(MatiService)}.{nameof(GetTokenAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var token = await _cache.GetRecordAsync<MatiTokenResponse>(key);
                return token.AccessToken;
            }

            var bytes = Encoding.UTF8.GetBytes($"{_options.ClientId}:{_options.ClientSecret}");
            var base64Credential = Convert.ToBase64String(bytes);

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.Endpoint}/oauth")
            {
                Headers =
                {
                    Authorization = new AuthenticationHeaderValue("Basic", base64Credential)
                },
                Content = new FormUrlEncodedContent(new List<KeyValuePair<string, string>>
                {
                    new("grant_type", "client_credentials")
                })
            };
            using var response = await _clientFactory.CreateClient("Mati").SendAsync(request);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var content = _jsonSerializer.Deserialize<MatiTokenResponse>(json);

            await _cache.SetRecordAsync(key, content, TimeSpan.FromSeconds(content.ExpiresIn - 100));

            return content.AccessToken;
        }

        private async Task<MultipartFormDataContent> CreateVerificationDocumentContentAsync(params MatiVerificationContent[] contents)
        {
            var form = new MultipartFormDataContent();
            var inputs = new List<dynamic>();
            foreach (var content in contents)
            {
                var stream = new MemoryStream();
                content.Stream.Position = 0;
                await content.Stream.CopyToAsync(stream);
                var bytes = stream.ToArray();
                var byteContent = new ByteArrayContent(bytes);
                var name = content.FileType switch
                {
                    FileType.Passport => "document",
                    FileType.NationalIdFront => "document",
                    FileType.NationalIdBack => "document",
                    FileType.SelfieVideo => "video",
                    _ => null
                };
                form.Add(byteContent, name!, content.FileName);

                inputs.Add(
                    new
                    {
                        inputType = content.FileType switch
                        {
                            FileType.Passport => "document-photo",
                            FileType.NationalIdBack => "document-photo",
                            FileType.NationalIdFront => "document-photo",
                            FileType.SelfieVideo => "selfie-video",
                            _ => null
                        },
                        group = content.FileType switch
                        {
                            FileType.SelfieVideo => (int?)null,
                            _ => 0
                        },
                        data = new
                        {
                            type = content.FileType switch
                            {
                                FileType.Passport => "passport",
                                FileType.NationalIdBack => "national-id",
                                FileType.NationalIdFront => "national-id",
                                _ => null
                            },
                            page = content.FileType switch
                            {
                                FileType.Passport => "front",
                                FileType.NationalIdFront => "front",
                                FileType.NationalIdBack => "back",
                                _ => null
                            },
                            country = content.CountryCode,
                            filename = content.FileType.ToString()
                        }
                    });
            }

            var json = _jsonSerializer.Serialize(inputs, new JsonSerializerOptions { IgnoreNullValues = true });
            var stringContent = new StringContent(json);
            form.Add(stringContent, "inputs");
            return form;
        }
    }
}
