using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.PassportValidateList;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetPassportValidateListQuery
{
    public class GetPassportValidateListQuery : AzureAdHttpContextRequest, IRequest<GetPassportValidateListQueryResult>
    {
        public string Id { get; set; }
    }

    internal class GetPassportValidateListQueryHandler : IRequestHandler<GetPassportValidateListQuery, GetPassportValidateListQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IVerificationRepository<PassportValidateList> _validateRepository;
        private readonly IMapper _mapper;

        public GetPassportValidateListQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IVerificationRepository<PassportValidateList> validateRepository,
            IExchangeRepository<VerificationModel> verificationInvestorRepository,
            IMapper mapper)
        {
            _validateRepository = validateRepository;
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPassportValidateListQueryResult> Handle(GetPassportValidateListQuery request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.Id);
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
