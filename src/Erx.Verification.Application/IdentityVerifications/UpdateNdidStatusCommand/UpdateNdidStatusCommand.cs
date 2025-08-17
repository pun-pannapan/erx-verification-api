using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateKycApplicationCommand;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.UpdateNdidStatusCommand
{
    public class UpdateNdidStatusCommand : AzureAdHttpContextRequest, IRequest<UpdateNdidStatusCommandResult>
    {
        public string ApplicationId { get; set; }
    }

    internal class UpdateNdidStatusCommandHandler : IRequestHandler<UpdateNdidStatusCommand, UpdateNdidStatusCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger _logger;
        private readonly IMediator _mediator;
        private readonly IApexService _apexService;

        public UpdateNdidStatusCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IDateTimeProvider dateTimeProvider,
            IApexService apexService,
            ILogger logger,
            IMediator mediator)
        {
            _kycRepository = kycRepository;
            _investorRepository = investorRepository;
            _investorV2Repository = investorV2Repository;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<UpdateNdidStatusCommandResult> Handle(UpdateNdidStatusCommand request, CancellationToken cancellationToken)
        {
            var application = await _kycRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            if (application == null)
                return new UpdateNdidStatusCommandResult();

            try
            {
                var bypassMessage = "Bypass Ndid from OC";
                var verifyBy = request.Name;
                var oktaId = application.OktaId;
                application.CurrentVerificationLevel = 1;
                application.IdentityThirdParty.Ndid.Status = NdidStatusCode.Success;
                application.IdentityThirdParty.Ndid.StatusNameDisplay = string.Format("{0} {1}", NdidStatusDisplayName.Success, bypassMessage);
                application.IdentityThirdParty.Ndid.StatusName = nameof(NdidStatus.Completed);
                application.IdentityThirdParty.Ndid.StatusNdid = nameof(NdidStatus.Completed);
                application.IdentityThirdParty.Ndid.VerifyBy = verifyBy;
                application.IdentityThirdParty.Ndid.RequestMessage = new NdidMessage() { En = bypassMessage, Th = bypassMessage };
                await UpdateKycApplicationAsync(application, cancellationToken);

                var investor = (await _investorRepository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == oktaId))).FirstOrDefault();
                if (investor != null && investor.identityThirdParty != null && investor.identityThirdParty.Ndid != null)
                {
                    investor.identityThirdParty.Ndid.Status = NdidStatusCode.Success;
                }
                else
                {
                    investor.identityThirdParty = new IdentityThirdParty();
                    investor.identityThirdParty.Ndid = new Ndid();
                    investor.identityThirdParty.Ndid.Status = NdidStatusCode.Success;
                    investor.identityThirdParty.Ndid.StatusNameDisplay = string.Format("{0} {1}", NdidStatusDisplayName.Success, bypassMessage);
                    investor.identityThirdParty.Ndid.StatusName = nameof(NdidStatus.Completed);
                    investor.identityThirdParty.Ndid.StatusNdid = nameof(NdidStatus.Completed);
                    investor.identityThirdParty.Ndid.RequestMessage = new NdidMessage() { En = bypassMessage, Th = bypassMessage };
                    investor.identityThirdParty.Ndid.Idp = new Idp();
                }

                investor.identityThirdParty.Ndid.VerifyBy = verifyBy;
                investor.identityThirdParty.Ndid.TransactionDateTime = _dateTimeProvider.ThaiTime;
                await UpdateInvestorAsync(investor);
                await UpdateInvestorV2Async(oktaId, investor.identityThirdParty, cancellationToken);
            }
            catch (Exception e)
            {
                _logger.Error(e, "Ndid error");
            }
            return new UpdateNdidStatusCommandResult();
        }

        private async Task UpdateInvestorAsync(Investor investor)
        {
            await _investorRepository.UpdateEntityAsync(investor);
        }

        private async Task UpdateKycApplicationAsync(KycApplication application, CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateKycApplicationCommand
            {
                Application = application,
                NextState = application.State.ToString()
            }, cancellationToken);
        }

        private async Task UpdateInvestorV2Async(string oktaId, IdentityThirdParty identityThirdParty, CancellationToken cancellationToken)
        {
            var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == oktaId), cancellationToken)).FirstOrDefault();

            if (investorV2 != null)
            {
                var verlevel = new object();
                verlevel = 1;
                investorV2.ApexPrimaryAccountVerificationLevel = verlevel;
                investorV2.IdentityThirdParty = identityThirdParty;
                await _investorV2Repository.UpdateEntityAsync(investorV2);
            }
        }
    }
}
