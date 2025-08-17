using Autofac;
using Azure.Storage.Blobs;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.QueueObjects;
using Erx.Verification.Infrastructure.Apex;
using Erx.Verification.Infrastructure.Options;
using Erx.Verification.Infrastructure.Persistence;
using Erx.Verification.Infrastructure.Services;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Okta.Sdk;
using Okta.Sdk.Configuration;
using SendGrid;
using StackExchange.Redis;
using System.Reflection;
using System.Security.Authentication;
using System.Threading.Channels;
using Module = Autofac.Module;

namespace Erx.Verification.Infrastructure
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
                .AsImplementedInterfaces();

            builder.RegisterModule<Application.AutofacModule>();

            builder.RegisterDecorator<ApexCacheService, IApexService>();

            builder.RegisterDecorator<ExcelService, IExcelService>();

            builder.RegisterDecorator<MySqlCacheRepository, IMySqlRepository>();

            builder.RegisterGeneric(typeof(ExchangeRepository<>)).AsImplementedInterfaces();

            builder.RegisterGeneric(typeof(SecRepository<>)).AsImplementedInterfaces();

            builder.RegisterGeneric(typeof(VerificationRepository<>)).AsImplementedInterfaces();

            builder.RegisterGenericDecorator(typeof(VerificationCacheRepository<>), typeof(IVerificationRepository<>));

            builder.RegisterGeneric(typeof(MasterDataRepository<>)).AsImplementedInterfaces();

            builder.RegisterGenericDecorator(typeof(MasterDataCacheRepository<>), typeof(IMasterDataRepository<>));

            builder.RegisterGeneric(typeof(BackgroundQueueService<>)).AsImplementedInterfaces();

            builder.Register(e => Channel.CreateUnbounded<IdentityCheckModel>()).SingleInstance();

            builder.Register(e => Channel.CreateUnbounded<SendEmailToAllInvestorModel>()).SingleInstance();

            builder.Register(e => Channel.CreateUnbounded<SendEmailListToInvestorModel>()).SingleInstance();

            builder.Register(e =>
            {
                var config = e.Resolve<IConfiguration>();
                var oktaClient = new OktaClient(new OktaClientConfiguration
                {
                    AuthorizationMode = AuthorizationMode.SSWS,
                    OktaDomain = config["Okta:OktaDomain"],
                    Token = config["OktaClientConfiguration:Token"]
                });
                return oktaClient;
            }).AsImplementedInterfaces();

            builder.Register(e =>
            {
                var config = e.Resolve<IConfiguration>();
                var apiKey = config["SendGrid:ApiKey"];
                return new SendGridClient(apiKey);
            }).AsImplementedInterfaces();

            builder.Register(e =>
            {
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("Redis");
                var connection = ConnectionMultiplexer.Connect(connectionString, options =>
                {
                    options.ConnectRetry = 10;
                    options.ConnectTimeout = 20000;
                    options.AsyncTimeout = 20000;
                    options.SslProtocols = SslProtocols.Tls12;
                    options.SyncTimeout = 20000;
                });
                return connection;
            }).AsImplementedInterfaces().SingleInstance();

            builder.Register(e =>
            {
                var multiplexer = e.Resolve<IConnectionMultiplexer>();
                return multiplexer.GetDatabase();
            }).AsImplementedInterfaces().InstancePerLifetimeScope();

            builder.Register(e =>
            {
                var options = new CosmosClientOptions
                {
                    SerializerOptions = new CosmosSerializationOptions
                    {
                        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                    },
                    ConnectionMode = ConnectionMode.Direct
                };
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("CosmosDb");
                return new CosmosClient(connectionString, options);
            }).AsSelf().AsImplementedInterfaces().SingleInstance();

            builder.Register(sp =>
            {
                var options = sp.Resolve<IOptions<BlobOptions>>();
                var connectionString = $"DefaultEndpointsProtocol=https;AccountName={options.Value.AccountName};" +
                                       $"AccountKey={options.Value.ApiKey};" +
                                       "EndpointSuffix=core.windows.net";
                return new BlobServiceClient(connectionString);
            });

            builder.Register(sp =>
            {
                var client = sp.Resolve<BlobServiceClient>();
                var options = sp.Resolve<IOptions<BlobOptions>>();
                return client.GetBlobContainerClient(options.Value.ContainerName);
            });

            builder.Register(e =>
            {
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("MySql");
                return new MySqlConnection(connectionString);
            }).AsSelf().AsImplementedInterfaces().InstancePerLifetimeScope();
        }
    }
}
