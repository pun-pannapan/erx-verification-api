using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetFatcaTermsQuery
{
    public class GetFatcaTermsQuery : KycApplicationRequest, IRequest<GetFatcaTermsQueryResult>
    {
    }

    internal class GetFatcaTermsQueryHandler : IRequestHandler<GetFatcaTermsQuery, GetFatcaTermsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public GetFatcaTermsQueryHandler(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public async Task<GetFatcaTermsQueryResult> Handle(GetFatcaTermsQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            if (application.Fatca is null) return new GetFatcaTermsQueryResult();
            var fatca = application.Fatca;
            return new GetFatcaTermsQueryResult
            {
                IsAcceptedTermsAndConditions = fatca.IsAcceptedTermsAndConditions,
                AcceptedTermsAndConditionsDateTime = fatca.AcceptedTermsAndConditionDateTime
            };
        }
    }
}
