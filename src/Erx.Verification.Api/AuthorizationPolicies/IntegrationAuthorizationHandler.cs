using Erx.Verification.Api.Authentications;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace Erx.Verification.Api.AuthorizationPolicies
{
    public class IntegrationAuthorizationRequirement : IAuthorizationRequirement { }
    public class IntegrationAuthorizationHandler : AuthorizationHandler<IntegrationAuthorizationRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, IntegrationAuthorizationRequirement requirement)
        {
            if (context.User.HasClaim(ApiKeyAuthenticationDefaults.Claim, "*"))
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
