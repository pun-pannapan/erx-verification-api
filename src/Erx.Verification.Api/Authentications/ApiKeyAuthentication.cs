using Erx.Verification.Application.ApiKey.Queries.GetApiKeyQuery;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Authentications
{
    public static class ApiKeyAuthenticationDefaults
    {
        public const string SchemaName = "ApiKey";
        public const string TokenClaimName = "Token";
        public const string Claim = "Claim";
        public const string PiiPolicy = "PiiPolicy";
        public const string IntegrationPolicy = "IntegrationPolicy";
    }

    public class ApiKeyAuthentication : AuthenticationHandler<ApiKeyAuthenticationOptions>
    {
        private readonly IMediator _mediator;

        public ApiKeyAuthentication(
            IOptionsMonitor<ApiKeyAuthenticationOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            IMediator mediator) : base(options, logger, encoder, clock)
        {
            _mediator = mediator;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            try
            {
                var apiKey = string.Empty;
                foreach (var key in Options.HeaderKeys)
                {
                    if (!Request.Headers.TryGetValue(key, out var k)) continue;

                    apiKey = k.FirstOrDefault();
                    break;
                }

                if (string.IsNullOrWhiteSpace(apiKey))
                    return AuthenticateResult.NoResult();
                var member = await _mediator.Send(new GetApiKeyQuery { ApiKey = apiKey });
                if (member is null)
                    return AuthenticateResult.Fail("Invalid API Key provided.");

                var identity = new ClaimsIdentity(Scheme.Name);
                identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, member.Name, ClaimValueTypes.String, ApiKeyAuthenticationDefaults.SchemaName));
                var tokens = member.Tokens.Select(e => new Claim(ApiKeyAuthenticationDefaults.TokenClaimName, e, ClaimValueTypes.String, ApiKeyAuthenticationDefaults.SchemaName));
                identity.AddClaims(tokens);

                var claims = member.Claims.Select(e => new Claim(ApiKeyAuthenticationDefaults.Claim, e, ClaimValueTypes.String, ApiKeyAuthenticationDefaults.SchemaName));
                identity.AddClaims(claims);
                var principal = new ClaimsPrincipal(identity);
                return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
            }
            catch
            {
                return AuthenticateResult.NoResult();
            }
        }
    }
}
