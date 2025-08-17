using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetActiveInvestorEmailQuery
{
    public class GetActiveInvestorEmailQuery : IRequest<GetActiveInvestorEmailQueryResult>
    {
    }

    internal class GetActiveInvestorEmailQueryHandler : IRequestHandler<GetActiveInvestorEmailQuery, GetActiveInvestorEmailQueryResult>
    {
        private readonly IExchangeRepository<Investor> _repository;

        public GetActiveInvestorEmailQueryHandler(IExchangeRepository<Investor> repository)
        {
            _repository = repository;
        }

        public async Task<GetActiveInvestorEmailQueryResult> Handle(GetActiveInvestorEmailQuery request, CancellationToken cancellationToken)
        {
            var query = await _repository.QueryDefinitionAsync(
                                                e => e.Where(
                                                    f => f.EmailAddresses != null &&
                                                    f.EmailAddresses.Any() &&
                                                    !f.IsRejectEmailSent &&
                                                    f.RejectReason == null &&
                                                    f.AccountOpenedDate != null &&
                                                    f.AccountClosedDate == null
                                            ), cancellationToken);

            var investors = query
                .Select(e => e.EmailAddresses.FirstOrDefault(x => x.IsPrimary))
                .Select(e => e.Address)
                .ToList();

            return new GetActiveInvestorEmailQueryResult
            {
                Count = investors.Count,
                Emails = investors
            };
        }
    }
}
