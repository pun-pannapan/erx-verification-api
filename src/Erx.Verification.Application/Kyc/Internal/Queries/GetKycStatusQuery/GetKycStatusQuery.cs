using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Exchange;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetKycStatusQuery
{
    public class GetKycStatusQuery : KycApplicationRequest, IRequest<GetKycStatusQueryResult>
    {
    }

    internal class GetKycStatusQueryHandler : IRequestHandler<GetKycStatusQuery, GetKycStatusQueryResult>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetKycStatusQueryHandler(
            IExchangeRepository<Investor> investorRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _investorRepository = investorRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetKycStatusQueryResult> Handle(GetKycStatusQuery request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            var currentDateTime = _dateTimeProvider.UtcNow;
            if (investor is null) return new GetKycStatusQueryResult
            {
                IsCorporate = false,
                RemainingDays = 0,
                NextKycDateTime = currentDateTime
            };

            var nextTestDate = investor.SuitabilityTest?.NextTestDate?.UtcDateTime ?? _dateTimeProvider.UtcNow;
            var remainingDays = nextTestDate > currentDateTime
                ? (nextTestDate - currentDateTime).Days
                : 0;

            return new GetKycStatusQueryResult
            {
                IsCorporate = investor.IsCorporate,
                NextKycDateTime = nextTestDate,
                RemainingDays = remainingDays
            };
        }
    }
}
