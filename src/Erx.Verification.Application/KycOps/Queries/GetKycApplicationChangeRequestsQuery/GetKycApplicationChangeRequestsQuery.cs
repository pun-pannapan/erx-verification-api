using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using ERX.Axis.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestsQuery
{
    public class GetKycApplicationChangeRequestsQuery : AzureAdHttpContextRequest, IRequest<GetKycApplicationChangeRequestsQueryResult>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    internal class GetKycApplicationChangeRequestsQueryHandler : IRequestHandler<GetKycApplicationChangeRequestsQuery, GetKycApplicationChangeRequestsQueryResult>
    {
        private readonly IVerificationRepository<KycApplicationChangeRequest> _changeRequestRepository;

        public GetKycApplicationChangeRequestsQueryHandler(IVerificationRepository<KycApplicationChangeRequest> changeRequestRepository)
        {
            _changeRequestRepository = changeRequestRepository;
        }

        public async Task<GetKycApplicationChangeRequestsQueryResult> Handle(GetKycApplicationChangeRequestsQuery request, CancellationToken cancellationToken)
        {
            var query = await _changeRequestRepository.QueryDefinitionAsync(e => e.Where(f => f.Status == ChangeRequestStatus.Pending), cancellationToken: cancellationToken);

            var count = query.Count();
            request.Page = request.Page < 1 ? 1 : request.Page;
            request.PageSize = request.PageSize < 1 ? 1 : request.PageSize;
            var skip = (request.Page - 1) * request.PageSize;
            var results = query
                .OrderByDescending(e => e.LastUpdatedDateTime)
                .Skip(skip)
                .Take(request.PageSize)
                .Select(e => new KycApplicationChangeRequestData
                {
                    Status = e.Status,
                    FirstNameEnglish = e.Before.FirstNameEnglish,
                    MiddleNameEnglish = e.Before.MiddleNameEnglish,
                    LastNameEnglish = e.Before.LastNameEnglish,
                    CustomerType = CustomerType.IndividualInvestorDomestic, // todo: mapping
                    EmailAddress = e.Before.EmailAddress,
                    CreatedDateTime = e.CreatedDateTime,
                    Id = e.Id,
                    RequestedBy = e.RequestedBy,
                    UpdatedStatusBy = e.UpdatedStatusBy,
                    LastUpdatedDateTime = e.LastUpdatedDateTime,
                    RejectReason = e.RejectReason
                })
                .ToList();

            return new GetKycApplicationChangeRequestsQueryResult
            {
                Total = count,
                Page = request.Page,
                PageSize = request.PageSize,
                Pages = (count + request.PageSize) / request.PageSize,
                HasMore = count > (skip + request.PageSize),
                Applications = results
            };
        }
    }
}
