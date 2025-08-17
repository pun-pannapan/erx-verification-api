using Autofac;
using Autofac.Extensions.DependencyInjection;
using Blockchain.Publish.Api.ScheduleJobs;
using Erx.Verification.Api.Authentications;
using Erx.Verification.Api.AuthorizationPolicies;
using Erx.Verification.Api.HostedServices;
using Erx.Verification.Api.Middlewares;
using Erx.Verification.Api.SwaggerConfigs;
using Erx.Verification.Application;
using Erx.Verification.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using Okta.AspNetCore;
using Quartz;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Erx.Verification.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        public ILifetimeScope AutofacContainer { get; private set; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            static void SetJsonSerializerOptions(JsonSerializerOptions options)
            {
                options.PropertyNameCaseInsensitive = true;
                options.NumberHandling = JsonNumberHandling.AllowReadingFromString;
                options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

                options.Converters.Add(new JsonStringEnumConverter());
            }

            services.AddHealthChecks();
            services.AddOptions<JsonSerializerOptions>().Configure(SetJsonSerializerOptions);
            services.AddApplicationInsightsTelemetry();

            services.AddHttpClient("Ip", client =>
            {
                client.BaseAddress = new Uri("https://api.ipify.org");
            });

            services
                .AddHttpContextAccessor()
                .AddHttpClient()
                .AddApplication(Configuration)
                .AddInfrastructure(Configuration)
                .AddCors()
                .Configure<RouteOptions>(options => { options.LowercaseUrls = true; })
                .AddApiVersioning(options =>
                {
                    // reporting api versions will return the headers "api-supported-versions" and "api-deprecated-versions"
                    options.ReportApiVersions = true;
                    options.ErrorResponses = new UnsupportedApiVersion();
                    options.AssumeDefaultVersionWhenUnspecified = true;
                    options.DefaultApiVersion = new ApiVersion(1, 0);
                })
                .AddVersionedApiExplorer(options =>
                {
                    // add the versioned api explorer, which also adds IApiVersionDescriptionProvider service
                    // note: the specified format code will format the version as "'v'major[.minor][-status]"
                    options.GroupNameFormat = "'v'VVV";

                    // note: this option is only necessary when versioning by url segment. the SubstitutionFormat
                    // can also be used to control the format of the API version in route templates
                    options.SubstituteApiVersionInUrl = true;
                })
                .AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>()
                .AddSwaggerGen(options =>
                {
                    // add a custom operation filter which sets default values
                    options.OperationFilter<SwaggerDefaultValues>();

                    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                    options.IncludeXmlComments(xmlPath);
                });

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = OktaDefaults.ApiAuthenticationScheme;
                    options.DefaultChallengeScheme = OktaDefaults.ApiAuthenticationScheme;
                    options.DefaultSignInScheme = OktaDefaults.ApiAuthenticationScheme;
                })
                .AddOktaWebApi(new OktaWebApiOptions
                {
                    OktaDomain = Configuration["Okta:OktaDomain"],
                    Audience = Configuration["Okta:Audience"],
                    AuthorizationServerId = Configuration["Okta:AuthorizationServerId"]
                })
                .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthentication>(ApiKeyAuthenticationDefaults.SchemaName,
                    options =>
                    {
                        options.HeaderKeys = new List<string>
                        {
                            "ERX-PII-API-KEY",
                            "API-KEY"
                        };
                        options.ClaimsIssuer = "ERX-PII-API";
                    });

            services.AddMicrosoftIdentityWebApiAuthentication(Configuration, jwtBearerScheme: "OC");

            services.AddAuthorization(options =>
            {
                options.AddPolicy(ApiKeyAuthenticationDefaults.PiiPolicy, policy => policy.AddRequirements(new PiiAuthorizationRequirement()));
                options.AddPolicy(ApiKeyAuthenticationDefaults.IntegrationPolicy, policy => policy.AddRequirements(new IntegrationAuthorizationRequirement()));
            });

            services.AddControllers()
                .AddJsonOptions(options => SetJsonSerializerOptions(options.JsonSerializerOptions));

            services.AddQuartz(q =>
            {
                q.SchedulerId = "ERX-Quartz";

                q.UseMicrosoftDependencyInjectionJobFactory();

                q.ScheduleJob<ResetVerificationLevelService>(trigger => trigger
                    .WithIdentity("ResetVerificationLevel Service Trigger")
                    .StartAt(DateTime.Now.AddDays(1).Date)
                    .WithSimpleSchedule(x => x.WithIntervalInHours(24).RepeatForever())
                    .WithDescription("ResetVerificationLevelService single call at every night.")
                );

                q.AddPepListSchedule<DailyCheckPepList>(Configuration);
                q.AddPassportMatchSchedule<PassportValidateChannel>(Configuration);
            });

            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
            });
        }

        // ConfigureContainer is where you can register things directly
        // with Autofac. This runs after ConfigureServices so the things
        // here will override registrations made in ConfigureServices.
        // Don't build the container; that gets done for you by the factory.
        public void ConfigureContainer(ContainerBuilder builder)
        {
            // Register your own things directly with Autofac, like:
            builder.RegisterAssemblyModules(typeof(AutofacModule).Assembly);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IApiVersionDescriptionProvider provider)
        {
            // If, for some reason, you need a reference to the built container, you
            // can use the convenience extension method GetAutofacRoot.
            AutofacContainer = app.ApplicationServices.GetAutofacRoot().BeginLifetimeScope();

            if (env.IsDevelopment())
            {
                app
                    .UseDeveloperExceptionPage()
                    .UseSwagger(options => { options.RouteTemplate = "api-docs/{documentName}/docs.json"; })
                    .UseSwaggerUI(options =>
                    {
                        options.RoutePrefix = "api-docs";
                        foreach (var description in provider.ApiVersionDescriptions)
                        {
                            options.SwaggerEndpoint($"/api-docs/{description.GroupName}/docs.json", description.GroupName.ToUpperInvariant());
                        }
                    });
            }

            app.UseHttpsRedirection();

            // global cors policy
            app.UseCors(x => x
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true) // allow any origin
                .AllowCredentials()); // allow credentials

            app.UseRouting();

            app.UseHealthChecks("/");

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
