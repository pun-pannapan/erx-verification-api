using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Queries.IsUserVerifiedQuery
{
    public class IsUserVerifiedQuery : OktaHttpContextRequest, IRequest<IsUserVerifiedQueryResult>
    {
    }

    internal class IsUserVerifiedQueryHandler : IRequestHandler<IsUserVerifiedQuery, IsUserVerifiedQueryResult>
    {
        private readonly IOktaService _oktaService;
        private readonly OktaOptions _options;

        public IsUserVerifiedQueryHandler(IOktaService oktaService, IOptions<OktaOptions> options)
        {
            _oktaService = oktaService;
            _options = options.Value;
        }

        public async Task<IsUserVerifiedQueryResult> Handle(IsUserVerifiedQuery request, CancellationToken cancellationToken)
        {
            if (!_options.IsPhoneDuplicateCheck)
            {
                return new IsUserVerifiedQueryResult { Result = true };
            }

            var groupNames = await _oktaService.GetGroupNamesAsync(request.OktaId);
            var isVerified = groupNames.Any(e => e.ToLowerInvariant() == "verified");
            return new IsUserVerifiedQueryResult { Result = isVerified };
        }
    }
}
