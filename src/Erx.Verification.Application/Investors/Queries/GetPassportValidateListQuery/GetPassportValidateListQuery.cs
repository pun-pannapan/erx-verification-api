using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.PassportValidateList;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetPassportValidateListQuery
{
    public class GetPassportValidateListQuery : AzureAdHttpContextRequest, IRequest<GetPassportValidateListQueryResult>
    {
        public string Id { get; set; }
    }

    internal class GetPassportValidateListQueryHandler : IRequestHandler<GetPassportValidateListQuery, GetPassportValidateListQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IVerificationRepository<PassportValidateList> _validateRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IMapper _mapper;

        public GetPassportValidateListQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IVerificationRepository<PassportValidateList> validateRepository,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IMapper mapper)
        {
            _repository = repository;
            _validateRepository = validateRepository;
            _investorV2Repository = investorV2Repository;
            _mapper = mapper;
        }

        public async Task<GetPassportValidateListQueryResult> Handle(GetPassportValidateListQuery request, CancellationToken cancellationToken)
        {
            var investorV2 = await _investorV2Repository.GetEntityByIdAsync(request.Id);
            if (investorV2 is null) return default;

            var app = (await _repository.QueryDefinitionAsync(e => e.Where(c => c.OktaId == investorV2.OktaId), cancellationToken)).FirstOrDefault();
            if (app is null) return default;

            var validateList = await _validateRepository.QueryDefinitionAsync(e => e.Where(c => c.SourcePassport.ApplicationId == app.Id), cancellationToken);
            var result = new GetPassportValidateListQueryResult
            {
                Status = app.PassportValidate?.Status,
                VerifiedBy = app.PassportValidate?.VerifiedBy,
                VerifiedMessage = app.PassportValidate?.VerifiedMessage,
                PassportValidateDetails = validateList.Select(e => new PassportValidateDetail()
                {
                    Id = e.Id,
                    FuzzyRatio = e.FuzzyRatio,
                    PassportValidateType = e.PassportValidateType,
                    OktaId = e.TargetPassport.OktaId,
                    InvestorId = e.TargetPassport.InvestorId,
                    EmailAddress = e.TargetPassport.EmailAddress,
                    AccountStatus = e.TargetPassport.AccountStatus
                }).ToList()
            };

            return result;
        }

    }
}
