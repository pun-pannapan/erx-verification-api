using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNationalityQuery
{
    internal class GetNationalityQuery : KycApplicationRequest, IRequest<GetNationalityQueryResult>
    {
    }

    internal class GetNationalityQueryHandler : IRequestHandler<GetNationalityQuery, GetNationalityQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public GetNationalityQueryHandler(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public async Task<GetNationalityQueryResult> Handle(GetNationalityQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            return new GetNationalityQueryResult
            {
                NationalityId = application.Nationality?.Id,
                AccreditedInvestorType = application.AccreditedInvestorType
            };
        }
    }
}
