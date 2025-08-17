using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetTermsAndConditionsQuery
{
    internal class GetTermsAndConditionsQuery : KycApplicationRequest, IRequest<GetTermsAndConditionsQueryResult>
    {
    }

    internal class GetTermsAndConditionsQueryHandler : IRequestHandler<GetTermsAndConditionsQuery, GetTermsAndConditionsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public GetTermsAndConditionsQueryHandler(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public async Task<GetTermsAndConditionsQueryResult> Handle(GetTermsAndConditionsQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            return new GetTermsAndConditionsQueryResult
            {
                IsAcceptedTermsAndConditions = application.IsAcceptedTermsAndConditions ? true : null,
                AcceptedTermsAndConditionsDateTime = application.AcceptedTermsAndConditionsDateTime == DateTime.MinValue
                    ? null
                    : application.AcceptedTermsAndConditionsDateTime
            };
        }
    }
}
