using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetInvestorEmailListQuery
{
    public class GetInvestorEmailListQuery : IRequest<GetInvestorEmailListQueryResult>
    {
        public List<string> Emails { get; set; }
    }

    internal class GetInvestorEmailListQueryHandler : IRequestHandler<GetInvestorEmailListQuery, GetInvestorEmailListQueryResult>
    {
        public Task<GetInvestorEmailListQueryResult> Handle(GetInvestorEmailListQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new GetInvestorEmailListQueryResult
            {
                Count = request.Emails.Count,
                Emails = request.Emails
            });
        }
    }
}
