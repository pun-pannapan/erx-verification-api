using Erx.Verification.Application.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;

namespace Erx.Verification.Application
{
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<OktaOptions>().BindConfiguration("Okta");

            services.AddOptions<CreateTokenOptions>()
                .Configure(e =>
                {
                    e.TokenExpireMinutes = int.TryParse(configuration["TokenExpireMinutes"], out var value) ? value : 15;
                });

            services.AddOptions<SendPendingKycEmailOptions>()
                .Configure(e =>
                {
                    e.TemplateId = configuration["SendGrid:PendingInvestorNotificationTemplateId"];

                    e.DaysToSend = new HashSet<int>();
                    var settings = configuration["PendingInvestorEmailNotification:NoOfPendingDays"];
                    if (string.IsNullOrEmpty(settings))
                        return;

                    var numberOfPendingDaysSettings = settings.Split(',');
                    if (!numberOfPendingDaysSettings.Any())
                        return;

                    foreach (var day in numberOfPendingDaysSettings.Where(e => !string.IsNullOrWhiteSpace(e)))
                    {
                        if (int.TryParse(day, out var result))
                            e.DaysToSend.Add(result);
                    }
                });

            services.AddHttpClient("ExternalKyc", c =>
            {
                c.BaseAddress = new Uri(configuration["ExternalKyc:Endpoint"]);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            var certThumbprint = configuration["NdidRP:Thumbprint"];
            var validOnly = false;
            X509Certificate2 cert = null;
            using (var certStore = new X509Store(StoreName.My, StoreLocation.CurrentUser))
            {
                certStore.Open(OpenFlags.ReadOnly);
                var certCollection = certStore.Certificates.Find(X509FindType.FindByThumbprint, certThumbprint, validOnly);
                cert = certCollection.OfType<X509Certificate2>().FirstOrDefault();
            }

            services.AddOptions<NdidRPOptions>().BindConfiguration("NdidRP");
            services.AddHttpClient("NdidRP", (s, c) =>
            {
                var options = s.GetRequiredService<IOptions<NdidRPOptions>>().Value;
                c.BaseAddress = new Uri(options.Endpoint);
                c.DefaultRequestHeaders.Add("apikey", options.ApiKey);
                c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }).ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
                handler.ClientCertificates.Add(cert);
                return handler;
            });


            return services;
        }
    }
}
