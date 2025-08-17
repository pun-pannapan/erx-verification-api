using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Verifications.Queries.GetVerificationsQuery
{
    public class GetVerificationsQuery : IRequest<List<GetVerificationsQueryResult>>
    {
        public string InvestorId { get; set; }
    }

    internal class GetVerificationsQueryHandler : IRequestHandler<GetVerificationsQuery, List<GetVerificationsQueryResult>>
    {
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IExchangeRepository<Investor> _investorRepository;

        public GetVerificationsQueryHandler(
            IExchangeRepository<VerificationModel> repository,
            IExchangeRepository<Investor> investorRepository)
        {
            _repository = repository;
            _investorRepository = investorRepository;
        }

        public async Task<List<GetVerificationsQueryResult>> Handle(GetVerificationsQuery request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);

            var query = await _repository.QueryDefinitionAsync(e => e.Where(
                    f => f.InvestorId == request.InvestorId),
                cancellationToken);
            var verifications = query.ToList();
            var name = investor.IsCorporate
                ? $"{investor.CorporateNameEn}"
                : $"{investor.NamePrefix} {investor.GivenName} {investor.FamilyName}";

            return verifications.Select(model => new GetVerificationsQueryResult
            {
                Id = model.Id,
                Status = model.Status,
                RejectReason = model.RejectReason,
                Channel = model.Channel,
                CustomerName = name,
                Nationality = investor.Nationality,
                SubmittedDateTime = model.CreatedDateTime,
                VerifiedDateTime = model.LastUpdateDateTime,
                VerifiedBy = model.VerifiedBy,
                UploadedBy = model.UploadedBy,
                UploadedDateTime = model.UploadedDateTime
            }).ToList();
        }
    }
}
