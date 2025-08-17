using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetVerificationStatusQuery
{
    public class GetVerificationStatusQuery : OktaHttpContextRequest, IRequest<GetVerificationStatusQueryResult>
    {
    }

    internal class GetVerificationStatusQueryHandler : IRequestHandler<GetVerificationStatusQuery, GetVerificationStatusQueryResult>
    {
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IApexService _apexService;

        public GetVerificationStatusQueryHandler(
            IExchangeRepository<VerificationModel> repository,
            IApexService apexService,
            IExchangeRepository<Investor> investorRepository
        )
        {
            _repository = repository;
            _apexService = apexService;
            _investorRepository = investorRepository;
        }

        public async Task<GetVerificationStatusQueryResult> Handle(GetVerificationStatusQuery request, CancellationToken cancellationToken)
        {
            var results = await _repository.QueryDefinitionAsync(e => e.Where(f => f.InvestorId == request.InvestorId), cancellationToken);
            var verifications = results.OrderByDescending(e => e.Status).ToList();
            var isApproved = verifications.Any(e => e.Status == VerificationStatus.Approved);

            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            var accountInfos = await _apexService.GetAccountInfosAsync(request.OktaId, false);
            var result = new GetVerificationStatusQueryResult
            {
                Status = verifications.FirstOrDefault()?.Status ?? VerificationStatus.NotStart,
                Channel = verifications.FirstOrDefault()?.Channel,
                IsVerificationLevel1 = (!isApproved && !investor.IsCorporate && accountInfos.Any(e => e.VerificationLevel == 1)),
                IsVerificationLevel2 = !isApproved && !investor.IsCorporate && accountInfos.Any(e => e.VerificationLevel == 2)
            };

            if (accountInfos.Any(e => e.VerificationLevel == 1))
                result.IsVerificationLevel1 = false;

            return result;
        }
    }
}
