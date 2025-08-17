using MediatR;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.PipelineBehaviors
{
    internal class AzureAdHttpContextBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : AzureAdHttpContextRequest, IRequest<TResponse>
    {
        private readonly IHttpContextAccessor _httpContext;

        public AzureAdHttpContextBehavior(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            request.Name = _httpContext?.HttpContext?.User?.Claims.FirstOrDefault(e => e.Type == "name")?.Value ?? "LOCAL";
            return await next();
        }
    }
}
