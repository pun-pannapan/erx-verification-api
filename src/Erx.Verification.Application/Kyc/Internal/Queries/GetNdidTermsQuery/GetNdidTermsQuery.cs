using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNdidTermsQuery
{
    public class GetNdidTermsQuery : KycApplicationRequest, IRequest<GetNdidTermsQueryResult>
    {
    }

    internal class GetNdidTermsQueryHandler : IRequestHandler<GetNdidTermsQuery, GetNdidTermsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public GetNdidTermsQueryHandler(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public async Task<GetNdidTermsQueryResult> Handle(GetNdidTermsQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            var result = application.IdentityThirdParty == null ? false : application.IdentityThirdParty.Ndid.IsAcceptedNdidTermsAndConditions;
            return new GetNdidTermsQueryResult()
            {
                IsAcceptedNdidTermsAndConditions = result
            };
        }
    }
}
