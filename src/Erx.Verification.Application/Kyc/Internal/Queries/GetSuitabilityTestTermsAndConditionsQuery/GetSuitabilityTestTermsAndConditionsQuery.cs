using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSuitabilityTestTermsAndConditionsQuery
{
    public class GetSuitabilityTestTermsAndConditionsQuery : KycApplicationRequest, IRequest<GetSuitabilityTestTermsAndConditionsQueryResult>
    {
    }

    internal class GetSuitabilityTestTermsAndConditionsQueryHandler : IRequestHandler<GetSuitabilityTestTermsAndConditionsQuery, GetSuitabilityTestTermsAndConditionsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public GetSuitabilityTestTermsAndConditionsQueryHandler(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public async Task<GetSuitabilityTestTermsAndConditionsQueryResult> Handle(GetSuitabilityTestTermsAndConditionsQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            if (application.SuitabilityTest is null) return new GetSuitabilityTestTermsAndConditionsQueryResult();
            return new GetSuitabilityTestTermsAndConditionsQueryResult
            {
                Score = application.SuitabilityTest.Questions?.Sum(e => e.Score) ?? 0,
                IsAcceptedRisk = application.SuitabilityTest.IsAcceptedRisk
            };
        }
    }
}
