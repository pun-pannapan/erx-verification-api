using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.Verification.Api.AuthorizationPolicies
{
    public class PiiAuthorizationRequirement : IAuthorizationRequirement { }
    public class PiiAuthorizationHandler : AuthorizationHandler<PiiAuthorizationRequirement>
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public PiiAuthorizationHandler(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PiiAuthorizationRequirement requirement)
        {
            var route = _contextAccessor.HttpContext?.GetRouteData();
            if (route is null || !route.Values.TryGetValue("token", out var token))
            {
                return Task.CompletedTask;
            }

            var claims = context.User.Claims.Where(e => e.Type == "Token").Select(e => e.Value).ToList();
            if (claims.Any(e => e == "*") || claims.Any(e => e == token?.ToString()))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
