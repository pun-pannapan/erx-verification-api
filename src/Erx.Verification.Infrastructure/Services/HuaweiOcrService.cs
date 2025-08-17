using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class HuaweiOcrService : IOcrService
    {
        private readonly IHttpClientFactory _factory;
        private readonly HuaweiOptions _options;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly ICache _cache;

        public HuaweiOcrService(
            IHttpClientFactory factory,
            IOptions<HuaweiOptions> options,
            IJsonSerializer jsonSerializer,
            ICache cache)
        {
            _factory = factory;
            _jsonSerializer = jsonSerializer;
            _cache = cache;
            _options = options.Value;
        }

        public async Task<object> ReadPassportAsync(object rawObject)
        {
            var json = _jsonSerializer.Serialize(rawObject, new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            return await ReadAsync<object>("passport", json);
        }

        public async Task<OcrPassportResult> ReadPassportAsync(MemoryStream stream)
        {
            var base64 = GetBase64String(stream);
            var json = _jsonSerializer.Serialize(new
            {
                image = base64
            }, new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            var result = await ReadAsync<OcrPassportResponse>("passport", json);
            return result.Result;
        }

        public async Task<OcrThailandIdCardFrontResult> ReadThailandIdCardFrontAsync(MemoryStream stream, string investorGuid, string investorId)
        {
            var base64 = GetBase64String(stream);
            var json = _jsonSerializer.Serialize(new
            {
                image = base64,
                side = "front",
                return_text_location = true
            }, new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            var result = await ReadAsync<OcrThailandIdCardFrontResponse>("thailand-id-card", json);
            if (result?.Result is not null)
            {
                result.Result.InvestorGuid = investorGuid;
                result.Result.InvestorId = investorId;
                result.Result.ReligionTh = null;
            }
            return result?.Result;
        }

        public async Task<OcrThailandIdCardBackResult> ReadThailandIdCardBackAsync(MemoryStream stream)
        {
            var base64 = GetBase64String(stream);
            var json = _jsonSerializer.Serialize(new
            {
                image = base64,
                side = "back"
            }, new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            var result = await ReadAsync<OcrThailandIdCardBackResponse>("thailand-id-card", json);
            return result.Result;
        }

        private static string GetBase64String(MemoryStream stream)
        {
            stream.Position = 0;
            var bytes = stream.ToArray();
            var base64 = Convert.ToBase64String(bytes);
            stream.Position = 0;
            return base64;
        }

        private async Task<T> ReadAsync<T>(string path, string json)
        {
            var token = await GetAuthenticationTokenAsync();
            using var client = _factory.CreateClient("HuaweiService");
            client.DefaultRequestHeaders.Add("X-Auth-Token", token);
            using var request = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync($"/v2/{_options.ProjectId}/ocr/{path}", request);
            var jsonResponse = await response.Content.ReadAsStringAsync();
            return _jsonSerializer.Deserialize<T>(jsonResponse);
        }

        private async Task<string> GetAuthenticationTokenAsync()
        {
            var key = $"{nameof(HuaweiOcrService)}.{nameof(GetAuthenticationTokenAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<string>(key);
            }

            using var client = _factory.CreateClient("HuaweiTokenService");
            var obj = new
            {
                auth = new
                {
                    identity = new
                    {
                        methods = new List<string> { "password" },
                        password = new
                        {
                            user = new
                            {
                                name = _options.Username,
                                password = _options.Password,
                                domain = new
                                {
                                    name = _options.Domain
                                }
                            }
                        }
                    },
                    scope = new
                    {
                        project = new
                        {
                            name = _options.Region
                        }
                    }
                }
            };
            using var content = new StringContent(_jsonSerializer.Serialize(obj));
            using var response = await client.PostAsync("/v3/auth/tokens", content);
            response.EnsureSuccessStatusCode();
            if (!response.Headers.TryGetValues("X-Subject-Token", out var v))
            {
                throw new GenericException("Invalid OCR Credential");
            }

            var values = v.ToList();
            if (values.Count != 1)
            {
                throw new GenericException("Multiple OCR tokens in header");
            }

            var token = values.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new GenericException("OCR Token is nul");
            }

            await _cache.SetRecordAsync(key, token, TimeSpan.FromHours(23));
            return token;
        }
    }
}
