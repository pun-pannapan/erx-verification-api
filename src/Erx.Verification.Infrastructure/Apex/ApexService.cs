using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.ApexObjects;
using Serilog;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Apex
{
    internal class ApexService : IApexService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly ILogger _logger;

        public ApexService(IHttpClientFactory httpClientFactory, IJsonSerializer jsonSerializer, ILogger logger)
        {
            _httpClientFactory = httpClientFactory;
            _jsonSerializer = jsonSerializer;
            _logger = logger;
        }

        public async Task LoyaltyEnable(int accountId, string accountName, bool isEnable)
        {
            await ApexRequestAsync<object>("UpdateAccount", new
            {
                OMSID = 1,
                AccountId = accountId,
                AccountName = accountName,
                LoyaltyEnabled = isEnable,
                LoyaltyProductId = 6
            });
        }

        public async Task<ApexGetLevel1> GetLevel1Async(int instrumentId)
        {
            var level1 = await ApexRequestAsync<ApexGetLevel1>("GetLevel1", new
            {
                OMSId = 1,
                InstrumentId = instrumentId
            });
            return level1;
        }

        public async Task<List<ApexAccountPosition>> GetAccountPositionsAsync(int accountId)
        {
            var position = await ApexRequestAsync<List<ApexAccountPosition>>("GetAccountPositions", new
            {
                OMSId = 1,
                AccountId = accountId,
                IncludePending = true
            });
            return position;
        }

        public async Task<List<ApexAccountInfo>> GetAccountInfosAsync(string oktaId, bool throwIfNotSuccess = true)
        {
            var content = new
            {
                OMSId = 1,
                UserName = oktaId
            };
            var accounts = await ApexRequestAsync<List<ApexAccountInfo>>("GetUserAccountInfos", content, throwIfNotSuccess).ConfigureAwait(false);
            return accounts ?? new List<ApexAccountInfo>();
        }

        public Task UpdateAccountInfoAsync(ApexAccountInfo account)
        {
            return ApexRequestAsync<object>("UpdateAccount", account);
        }

        public Task SetUserInfoAsync(ApexUserInfoResponse user)
        {
            return ApexRequestAsync<object>("SetUserInfo", user);
        }

        public async Task<ApexUserInfoResponse> GetUserInfoAsync(string oktaId, string email = null)
        {
            var content = new
            {
                OMSId = 1,
                UserName = oktaId,
                Email = email
            };
            var userInfo = await ApexRequestAsync<ApexUserInfoResponse>("GetUserInfo", content).ConfigureAwait(false);
            // TODO: To do refactor later since, response in case user not found will be different
            return userInfo is null || userInfo.AccountId == 0 ? null : userInfo;
        }

        public async Task<ApexUserInfoResponse> RegisterUserAsync(string oktaId, string email)
        {
            var content = new
            {
                UserInfo = new
                {
                    UserName = oktaId,
                    Email = email,
                    PasswordHash = Guid.NewGuid()
                },
                UserConfig = new List<object>(),
                OperatorId = 1
            };
            var userId = await ApexRequestAsync<ApexRegisterResponse>("RegisterUser", content).ConfigureAwait(false);
            // NOTE: To do refactor later since, response in case user not found will be different
            if (userId == null || userId.UserId == 0)
            {
                return null;
            }

            return await GetUserInfoAsync(oktaId, email).ConfigureAwait(false);
        }

        public async Task<bool> CancelAllOrdersAsync(int accountId)
        {
            var content = new
            {
                OMSId = 1,
                AccountId = accountId
            };
            var response = await ApexRequestAsync<CancelAllOrdersResponse>("CancelAllOrders", content, false);
            _logger
                .ForContext("Apex Response", response, true)
                .Debug("Cancel all orders for {AccountId}", accountId);
            return response.Result;
        }

        private async Task<T> ApexRequestAsync<T>(string function, object request, bool throwIfNotSuccess = true)
        {
            var jsonRequest = _jsonSerializer.Serialize(request, new JsonSerializerOptions());
            var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            using var client = _httpClientFactory.CreateClient("ApexService");
            using var response = await client.PostAsync(function, stringContent);
            if (throwIfNotSuccess)
            {
                response.EnsureSuccessStatusCode();
            }
            var json = await response.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(json)
                ? default
                : json.ToLowerInvariant().Contains("endpoint not found")
                    ? default
                    : _jsonSerializer.Deserialize<T>(json);
        }
    }
}
