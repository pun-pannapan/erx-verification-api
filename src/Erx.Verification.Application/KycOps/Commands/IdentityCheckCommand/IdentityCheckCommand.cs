using Erx.Verification.Application.IdentityVerifications.UpdateComplyAdvantageCommand;
using Erx.Verification.Application.IdentityVerifications.UpdateDopaStatusCommand;
using Erx.Verification.Application.IdentityVerifications.UpdateLedStatusCommand;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.IdentityCheckCommand
{
    public class IdentityCheckCommand : IRequest<IdentityCheckCommandResult>
    {
        public string ApplicationId { get; set; }
    }

    internal class IdentityCheckCommandHandler : IRequestHandler<IdentityCheckCommand, IdentityCheckCommandResult>
    {
        private readonly ILogger _logger;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IExchangeRepository<InvestorV2> _repositoryInvestorV2;
        private readonly IMediator _mediator;
        private readonly IApexService _apexService;

        public IdentityCheckCommandHandler(
            ILogger logger,
            IVerificationRepository<KycApplication> repository,
            IExchangeRepository<InvestorV2> repositoryInvestorV2,
            IMediator mediator,
            IApexService apexService)
        {
            _logger = logger;
            _repository = repository;
            _repositoryInvestorV2 = repositoryInvestorV2;
            _mediator = mediator;
            _apexService = apexService;
        }

        public async Task<IdentityCheckCommandResult> Handle(IdentityCheckCommand request, CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateDopaStatusCommand
            {
                ApplicationId = request.ApplicationId
            }, cancellationToken);

            await _mediator.Send(new UpdateLedStatusCommand
            {
                ApplicationId = request.ApplicationId
            }, cancellationToken);

            var app = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            if (app.IsRenewKyc)
            {
                if (app.Nationality.IsAmerican)
                {
                    app.AccreditedInvestorStatus = IdentityStatus.Completed;
                }

                _logger.Information("Update APEX account verification level");
                var accounts = await _apexService.GetAccountInfosAsync(app.OktaId);
                var account = accounts?.FirstOrDefault();
                if (account is not null && account.VerificationLevel == 98 && app.CurrentVerificationLevel.HasValue)
                {
                    var currentVerificationLevel = app.CurrentVerificationLevel.Value;
                    var investorV2 = (await _repositoryInvestorV2.QueryDefinitionAsync(x => x.Where(y => y.OktaId == app.OktaId))).FirstOrDefault();

                    if (investorV2 is not null)
                    {
                        _logger.Information("invertorItem is not null for app id {Id} and verification level {VerificationLevel}", app.Id, currentVerificationLevel);
                        investorV2.ApexPrimaryAccountVerificationLevel = currentVerificationLevel;
                        investorV2.IdentityThirdParty = app.IdentityThirdParty;
                        await _repositoryInvestorV2.UpdateEntityAsync(investorV2);
                    }

                    account.VerificationLevel = currentVerificationLevel;
                    await _apexService.UpdateAccountInfoAsync(account);
                }
            }
            else
            {
                await _mediator.Send(new UpdateComplyAdvantageCommand
                {
                    ApplicationId = request.ApplicationId
                }, cancellationToken);
            }

            var ndidStatus = app?.IdentityThirdParty?.Ndid?.Status ?? 1;

            if (app.Dopa.Status is IdentityStatus.Completed or IdentityStatus.NotRequired &&
                app.Led.Status is IdentityStatus.Completed or IdentityStatus.NotRequired &&
                app.MatiVerification.Status is IdentityStatus.Completed &&
                app.ComplyAdvantage.Status is IdentityStatus.Completed &&
                (!IsThaiInvestor(app.Nationality) || ndidStatus is NdidStatusCode.Success))
            {
                app.State = KycState.PendingRiskEvaluation;
            }

            _logger
                .ForContext("DOPA", app.Dopa, true)
                .ForContext("LED", app.Led, true)
                .ForContext("Mati", app.MatiVerification, true)
                .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                .ForContext("Ndid", ndidStatus, true)
                .Information("External identity evaluation - {Id}", request.ApplicationId);

            await _repository.UpdateEntityAsync(app);

            return new IdentityCheckCommandResult
            {
                IsSuccess = true
            };
        }

        private bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
           string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase) ||
           string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);
    }
}
