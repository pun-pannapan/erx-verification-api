using Erx.Verification.Application.IdentityVerifications;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.RiskLevelCheckCommand
{
    public class RiskLevelCheckCommand : IRequest<RiskLevelCheckCommandResult>
    {
        public string ApplicationId { get; set; }
    }

    internal class RiskLevelCheckCommandHandler : IRequestHandler<RiskLevelCheckCommand, RiskLevelCheckCommandResult>
    {
        private readonly ILogger _logger;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IOptions<NdidRPOptions> _ndidRpOptions;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;

        public RiskLevelCheckCommandHandler(
            ILogger logger,
            IVerificationRepository<KycApplication> repository,
            IMediator mediator,
            IOptions<NdidRPOptions> ndidRpOptions,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IDateTimeProvider dateTimeProvider)
        {
            _logger = logger;
            _repository = repository;
            _mediator = mediator;
            _ndidRpOptions = ndidRpOptions;
            _dateTimeProvider = dateTimeProvider;
            _investorV2Repository = investorV2Repository;
        }

        public async Task<RiskLevelCheckCommandResult> Handle(RiskLevelCheckCommand request, CancellationToken cancellationToken)
        {
            _logger.Information("start RiskLevelCheckCommandHandler");
            var app = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            var ndidStatus = app?.IdentityThirdParty?.Ndid?.Status ?? 1;

            if ((app.Dopa.Status != IdentityStatus.Completed && app.Dopa.Status != IdentityStatus.NotRequired) ||
                (app.Led.Status != IdentityStatus.Completed && app.Led.Status != IdentityStatus.NotRequired) ||
                app.MatiVerification.Status != IdentityStatus.Completed ||
                app.ComplyAdvantage.Status != IdentityStatus.Completed)
            {
                _logger
                    .ForContext("DOPA", app.Dopa, true)
                    .ForContext("LED", app.Led, true)
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .Warning("Risk level evaluation - {Id}", request.ApplicationId);
                return new RiskLevelCheckCommandResult { IsSuccess = false };
            }

            if (app.RiskLevel3?.Approves is not null && app.RiskLevel3.Approves.Any())
            {
                _logger.Information("RiskLevelCheckCommandHandler return new RiskLevelCheckCommandResult { IsSuccess = true }");
                return new RiskLevelCheckCommandResult { IsSuccess = true };
            }

            var notification = new RiskLevel3Notification
            {
                Application = app,
                Reasons = new List<Reason>()
            };
            // notification's reasons will be appended by all the rules
            await _mediator.Publish(notification, cancellationToken);
            var isRiskLevel3 = notification.Reasons.Any();
            _logger.Information($"RiskLevelCheckCommandHandler isRiskLevel3 {isRiskLevel3} | OktaId {app.OktaId}");
            app.RiskLevel3 ??= new RiskLevel3
            {
                Reasons = new List<Reason>(),
                LastUpdateDateTime = _dateTimeProvider.UtcNow
            };
            app.RiskLevel3.Reasons = notification.Reasons;
            app.RiskLevel3.RiskLevel = isRiskLevel3 ? 3 : 2;
            app.RiskLevel3.Status = app.IsRenewKyc
                ? IdentityStatus.Completed
                : isRiskLevel3
                    ? IdentityStatus.InvalidIdentity
                    : IdentityStatus.Completed;

            if (app.IsRenewKyc)
            {
                var riskLevel = app.Investor.IsRiskLevel3 ? 3 : 2;

                if (app.RiskLevel3.RiskLevel == riskLevel)
                {
                    app.RiskUpdateApprove = new RiskUpdateApprove { Status = IdentityStatus.Completed };
                }
                else
                {
                    app.RiskUpdateApprove ??= app.RiskLevel3.RiskLevel == riskLevel
                        ? new RiskUpdateApprove { Status = IdentityStatus.Completed }
                        : new RiskUpdateApprove { Status = IdentityStatus.InvalidIdentity };
                }
            }

            var investorV2 = await _investorV2Repository.QueryDefinitionAsync(a =>
                                              a.Where(c => c.OktaId == app.OktaId),
                                              cancellationToken);
            var accountRiskLevel = investorV2.FirstOrDefault().AccountRiskLevel;

            _logger.Information($"RiskLevelCheckCommandHandler accountRiskLevel {accountRiskLevel}");

            if (accountRiskLevel != 0 && app.RiskLevel3.RiskLevel < accountRiskLevel)
            {
                app.RiskLevel3.RiskLevel = accountRiskLevel;
            }

            _logger
                .ForContext("RiskUpdateApprove", app.RiskUpdateApprove, true)
                .ForContext("Risk Level 3", app.RiskLevel3, true)
                .Information("Risk level evaluation - {Id}", request.ApplicationId);

            await _repository.UpdateEntityAsync(app);
            return new RiskLevelCheckCommandResult { IsSuccess = true };
        }

        private bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
           string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase) ||
           string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);
    }
}
