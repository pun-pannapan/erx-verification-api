using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using Serilog;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.ResetVerificationLevelCommand
{
    public class ResetVerificationLevelCommand : IRequest<ResetVerificationLevelCommandResult>
    {
        public string DateTime { get; set; }
        public string OktaId { get; set; }
    }

    internal class ResetVerificationLevelCommandHandler : IRequestHandler<ResetVerificationLevelCommand, ResetVerificationLevelCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorV2> _repositoryInvestorV2;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IApexService _apexService;
        private readonly ILogger _logger;

        public ResetVerificationLevelCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<InvestorV2> repositoryInvestorV2,
            IDateTimeProvider dateTimeProvider,
            IApexService apexService,
            ILogger logger)
        {
            _kycRepository = kycRepository;
            _investorRepository = investorRepository;
            _repositoryInvestorV2 = repositoryInvestorV2;
            _dateTimeProvider = dateTimeProvider;
            _apexService = apexService;
            _logger = logger;
        }

        public async Task<ResetVerificationLevelCommandResult> Handle(ResetVerificationLevelCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Handling ResetVerificationLevelCommand for OktaId: {OktaId}", request.OktaId);

                DateTime datetime;

                // Check if the DateTime field is null or empty, and use the current date/time
                if (string.IsNullOrWhiteSpace(request.DateTime))
                {
                    datetime = _dateTimeProvider.UtcNow;
                }
                else if (!_dateTimeProvider.TryParse(request.DateTime, out datetime))
                {
                    // If the DateTime is not in a valid format, log an error and throw an exception
                    _logger.Error("Invalid DateTime format provided: {DateTime}", request.DateTime);
                    throw new ArgumentException("Invalid DateTime format", nameof(request.DateTime));
                }

                var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                        f.IsCorporate &&
                        !f.IsRejectEmailSent &&
                        f.AccountOpenedDate != null &&
                        f.AccountClosedDate == null &&
                        f.RejectReason == null &&
                        f.SuitabilityTest != null &&
                        f.SuitabilityTest.NextTestDate != null),
                    cancellationToken);

                if (!string.IsNullOrWhiteSpace(request.OktaId))
                {
                    query = query.Where(e => request.OktaId == e.OktaId);
                }

                var dueInvestors = query
                    .ToList()
                    .Where(e => (e.SuitabilityTest!.NextTestDate!.Value - datetime).Days <= 0)
                    .Select(e => new
                    {
                        RemainingDays = (e.SuitabilityTest!.NextTestDate!.Value - datetime).Days,
                        NextTestDate = e.SuitabilityTest!.NextTestDate!.Value.DateTime,
                        InvestorId = Uuid.Parse(e.Id).ToGuid().ToString("N"),
                        OktaId = e.OktaId,
                        Investor = e
                    })
                    .ToList();

                if (dueInvestors.Any())
                {
                    var applications = (await _kycRepository.QueryDefinitionAsync(e => e.Where(f =>
                            !(f.State == KycState.Completed || f.State == KycState.Rejected)),
                        cancellationToken)).ToDictionary(k => k.InvestorId);

                    var expiredInvestors = dueInvestors.Where(e => e.RemainingDays <= 0).Select(e => e);

                    foreach (var expiredInvestor in expiredInvestors)
                    {
                        await BlockUserActivityAsync(expiredInvestor.OktaId);
                    }
                }

                var queryActiveInvestors = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                        !f.IsRejectEmailSent &&
                        f.AccountOpenedDate != null &&
                        f.AccountClosedDate == null &&
                        f.RejectReason == null &&
                        f.SuitabilityTest != null &&
                        f.SuitabilityTest.NextTestDate != null),
                    cancellationToken);

                if (!string.IsNullOrWhiteSpace(request.OktaId))
                {
                    queryActiveInvestors = queryActiveInvestors.Where(e => request.OktaId == e.OktaId);
                }

                var nonDueInvestors = queryActiveInvestors
                    .ToList()
                    .Where(e => (e.SuitabilityTest!.NextTestDate!.Value - datetime).Days > 0)
                    .ToList();

                if (nonDueInvestors.Any())
                {
                    await UpdateNonDueInvestorsV2(nonDueInvestors, cancellationToken);
                }

                return new ResetVerificationLevelCommandResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while handling ResetVerificationLevelCommand for OktaId: {OktaId}", request.OktaId);
                throw;
            }
        }

        private async Task BlockUserActivityAsync(string id)
        {
            var accounts = await _apexService.GetAccountInfosAsync(id, false);
            var account = accounts?.FirstOrDefault();
            if (account is null || account.VerificationLevel is 0 or 98 or 999) return;

            account.VerificationLevel = 98;
            await _apexService.UpdateAccountInfoAsync(account);

            await _apexService.CancelAllOrdersAsync(account.AccountId);
        }

        private async Task UpdateNonDueInvestorsV2(List<Investor> allInvestors, CancellationToken cancellationToken)
        {
            // Process each non-due investor
            foreach (var investor in allInvestors)
            {
                try
                {
                    // Get account information from the Apex service
                    var accounts = await _apexService.GetAccountInfosAsync(investor.OktaId, false);
                    var account = accounts?.FirstOrDefault();

                    if (account != null)
                    {
                        _logger.Information("Processing InvestorId: {InvestorId}, OktaId: {OktaId}, AccountId: {AccountId}, VerificationLevel: {VerificationLevel}",
                            investor.Id, investor.OktaId, account.AccountId, account.VerificationLevel);

                        // Query the investorV2 information
                        var investorV2 = (await _repositoryInvestorV2.QueryDefinitionAsync(v2 => v2.Where(y => y.OktaId == investor.OktaId), cancellationToken)).FirstOrDefault();

                        if (investorV2 != null)
                        {
                            // Get the current verification level
                            int currentVerificationLevel = investorV2.ApexPrimaryAccountVerificationLevel is int lvl
                                ? lvl
                                : Convert.ToInt32(investorV2.ApexPrimaryAccountVerificationLevel);

                            var investorRiskLevel = investor.IsRiskLevel3 ? 3 : 2;                 

                            // Update the verification level if it differs from the account
                            if (account.VerificationLevel != currentVerificationLevel || investorV2.AccountRiskLevel != investorRiskLevel)
                            {
                                _logger.Information("Updating InvestorV2 for OktaId: {OktaId}. Old Verification Level: {OldVerificationLevel}, New Verification Level: {NewVerificationLevel}, Old Risk Level: {OldRiskLevel}, New Risk Level: {NewRiskLevel}",
                                    investor.OktaId, currentVerificationLevel, account.VerificationLevel, investorV2.AccountRiskLevel, investorRiskLevel);

                                // Assign the new verification level
                                investorV2.ApexPrimaryAccountVerificationLevel = account.VerificationLevel;

                                // Assign risk level based on whether the investor is marked as risk level 3
                                investorV2.AccountRiskLevel = investorRiskLevel;

                                await _repositoryInvestorV2.UpdateEntityAsync(investorV2);
                            }

                            // Update the investor's risk level if it differs
                            if (investor.RiskLevel != investorRiskLevel)
                            {
                                _logger.Information("Updating Investor for OktaId: {OktaId}. Old Risk Level: {OldRiskLevel}, New Risk Level: {NewRiskLevel}",
                                    investor.OktaId, investor.RiskLevel, investorRiskLevel);

                                investor.RiskLevel = investorRiskLevel;
                                await _investorRepository.UpdateEntityAsync(investor);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "Error updating InvestorV2 for InvestorId: {InvestorId}", investor.Id);
                }
            }
        }
    }
}
