using Erx.Verification.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Okta.Sdk;
using Okta.Sdk.Configuration;
using System;
using System.Net.Http.Headers;

namespace Erx.Verification.Infrastructure
{
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<CosmosDbOption>().BindConfiguration("CosmosDb");
            services.AddOptions<BlobOptions>().BindConfiguration("BlobService")
                .Configure(e =>
                {
                    e.ApiKey = configuration["BlobService:InvestorStorage:ApiKey"];
                });
            services.AddOptions<HuaweiOptions>().BindConfiguration("Ocr:Huawei")
                .Configure(e =>
                {
                    e.Password = configuration["core-huawei-cloud-lumen-password"];
                });
            services.AddOptions<MatiOptions>().BindConfiguration("Mati")
                .Configure(e =>
                {
                    e.ClientId = configuration["MatiServiceOptions:ClientId"];
                    e.ClientSecret = configuration["MatiServiceOptions:ClientSecret"];
                    e.MerchantSecret = configuration["MatiServiceOptions:MerchantSecret"];
                    e.Environment = configuration["Serilog:Properties:Environment"];
                });
            services.AddOptions<DopaOptions>().BindConfiguration("Dopa");
            services.AddOptions<SendGridOptions>().BindConfiguration("SendGrid");

            services.AddHttpClient("Sec", c =>
            {
                c.BaseAddress = new Uri(configuration["Sec:Endpoint"]);
            });

            services.AddHttpClient("Amlo", c =>
            {
                c.BaseAddress = new Uri(configuration["Amlo:Endpoint"]);
            });

            services.AddHttpClient("Dopa", c =>
            {
                var endpoint = configuration["Dopa:Endpoint"];
                c.BaseAddress = new Uri(endpoint);
            });

            services.AddHttpClient("Led", c =>
            {
                c.BaseAddress = new Uri(configuration["Led:Endpoint"]);
            });

            services.AddHttpClient("ComplyAdvantage", c =>
            {
                c.BaseAddress = new Uri(configuration["ComplyAdvantage:Endpoint"]);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
                c.DefaultRequestHeaders
                    .Add("Authorization", $"Token {configuration["ComplyAdvantage:ApiKey"]}");
            });

            services.AddHttpClient("ApexService", c =>
            {
                var endpoint = configuration["Apex:Endpoint"];
                c.BaseAddress = new Uri(endpoint);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddHttpClient("HuaweiService", c =>
            {
                var endpoint = configuration["Ocr:Huawei:Endpoint"];
                c.BaseAddress = new Uri(endpoint);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddHttpClient("HuaweiTokenService", c =>
            {
                var endpoint = configuration["Ocr:Huawei:TokenEndpoint"];
                c.BaseAddress = new Uri(endpoint);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddHttpClient("Mati", c =>
            {
                var endpoint = configuration["Mati:Endpoint"];
                c.BaseAddress = new Uri(endpoint);
            });

            services.AddSingleton<IOktaClient>(c => new OktaClient(new OktaClientConfiguration
            {
                AuthorizationMode = AuthorizationMode.SSWS,
                OktaDomain = configuration["Okta:OktaDomain"],
                Token = configuration["OktaClientConfiguration:Token"]
            }));

            return services;
        }
    }
}
