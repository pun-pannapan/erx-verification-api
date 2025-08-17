using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidTermsCommandMock
{
    public class UpdateNdidTermsCommandMock : UpdateKycApplicationRequest, IRequest<UpdateNdidTermsCommandResultMock>
    {
        [JsonPropertyName("isAcceptTnC")]
        public bool IsAcceptedNdidTermsAndConditions { get; set; }

        [JsonPropertyName("isCancelRequest")]
        public bool? IsCancelNdid { get; set; }
    }
    internal class UpdateNdidTermsCommandMockHandler : IRequestHandler<UpdateNdidTermsCommandMock, UpdateNdidTermsCommandResultMock>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateNdidTermsCommandMockHandler(IVerificationRepository<KycApplication> repository, IExchangeRepository<InvestorV2> investorV2Repository, IMediator mediator, IDateTimeProvider dateTimeProvider)
        {
            _kycRepository = repository;
            _investorV2Repository = investorV2Repository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateNdidTermsCommandResultMock> Handle(UpdateNdidTermsCommandMock request, CancellationToken cancellationToken)
        {
            var applicationId = request.ApplicationId;
            var application = await _kycRepository.GetEntityByIdAsync(applicationId, request.ApplicationId, skipCache: true);
            var identityThirdParty = new IdentityThirdParty();
            var oktaId = request.OktaId;
            identityThirdParty.Ndid = new Ndid()
            {
                Status = NdidStatusCode.Request,
                StatusNameDisplay = NdidStatusDisplayName.Request,
                StatusName = nameof(NdidStatus.Pending),
                StatusNdid = nameof(NdidStatus.Pending),
                AcceptedNdidTermsAndConditionDateTime = _dateTimeProvider.UtcNow
            };
            application.IdentityThirdParty = identityThirdParty;

            if (request.IsCancelNdid == null || request.IsCancelNdid == false)
            {
                application.IdentityThirdParty.Ndid.IsAcceptedNdidTermsAndConditions = request.IsAcceptedNdidTermsAndConditions;
            }
            else
            {
                application.State = KycState.NdidTerms;
                request.NextState = request.NextState;
            }

            await UpdateThirdPartyInvestorV2(oktaId, identityThirdParty);

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateNdidTermsCommandResultMock();
        }

        private async Task UpdateThirdPartyInvestorV2(string oktaId, IdentityThirdParty identityThirdParty)
        {
            var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == oktaId))).FirstOrDefault();

            if (investorV2 != null)
            {
                investorV2.IdentityThirdParty = identityThirdParty;
                await _investorV2Repository.UpdateEntityAsync(investorV2);
            }
        }
    }
}
