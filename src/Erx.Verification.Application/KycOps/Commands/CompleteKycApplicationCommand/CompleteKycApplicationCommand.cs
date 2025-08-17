using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateExchangeInvestorCommand;
using Erx.Verification.Application.Options;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CompleteKycApplicationCommand
{
    public class CompleteKycApplicationCommand : IRequest<CompleteKycApplicationCommandResult>
    {
        public string ApplicationId { get; set; }
    }

    internal class CompleteKycApplicationCommandHandler : IRequestHandler<CompleteKycApplicationCommand, CompleteKycApplicationCommandResult>
    {
        private readonly ILogger _logger;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IMediator _mediator;
        private readonly IOptions<NdidRPOptions> _ndidRpOptions;
        private readonly IApexService _apexService;

        public CompleteKycApplicationCommandHandler(ILogger logger,
                    IVerificationRepository<KycApplication> kycRepository,
                    IExchangeRepository<InvestorV2> investorRepository,
                    IMediator mediator,
                    IOptions<NdidRPOptions> ndidRpOptions,
                    IApexService apexService)
        {
            _logger = logger;
            _kycRepository = kycRepository;
            _investorV2Repository = investorRepository;
            _mediator = mediator;
            _ndidRpOptions = ndidRpOptions;
            _apexService = apexService;
        }

        public async Task<CompleteKycApplicationCommandResult> Handle(CompleteKycApplicationCommand request, CancellationToken cancellationToken)
        {

            if (!_ndidRpOptions.Value.EnableNdidCheckAutoApprove)
            {
                return await HandleCompleteKycApplicationWithOutNdid(request, cancellationToken);
            }

            var app = await _kycRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            // For foreigner
            if (!IsThaiInvestor(app.Nationality))
            {
                return await HandleCompleteKycApplicationForForeigners(request, app, cancellationToken);
            }

            if (app.Dopa is null ||
                app.Led is null ||
                app.MatiVerification is null ||
                app.ComplyAdvantage is null ||
                app.RiskLevel3 is null ||
                (IsThaiInvestor(app.Nationality) && app.IdentityThirdParty is null) ||
                app.KnowledgeTest is null
                )
            {
                _logger
                    .ForContext("DOPA", app.Dopa, true)
                    .ForContext("LED", app.Led, true)
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .ForContext("Risk Level 3", app.RiskLevel3, true)
                    .ForContext("IdentityThirdParty", app.IdentityThirdParty, true)
                    .ForContext("KnowledgeTest", app.KnowledgeTest, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            };

            /* 
             * Note that there is a possibility that app.IsInvestorUpdated gets updated to true by other processes. 
             * Then the renew KYC application is unable to be completed. 
             * So, assigning app.IsInvestorUpdated to false when app.IsRenewKyc is true
             */
            app.IsInvestorUpdated = app.IsRenewKyc ? false : app.IsInvestorUpdated;
            var ndidStatus = app?.IdentityThirdParty?.Ndid?.Status ?? 1;

            if (//app.IsInvestorUpdated ||
                //!app.Fatca.IsVerified ||
                (app.Dopa.Status != IdentityStatus.Completed && app.Dopa.Status != IdentityStatus.NotRequired) ||
                (app.Led.Status != IdentityStatus.Completed && app.Led.Status != IdentityStatus.NotRequired) ||
                (app.AccreditedInvestorStatus != IdentityStatus.Completed && app.AccreditedInvestorStatus != IdentityStatus.NotRequired) ||
                app.MatiVerification.Status != IdentityStatus.Completed ||
                app.ComplyAdvantage.Status != IdentityStatus.Completed ||
                app.RiskLevel3.Status != IdentityStatus.Completed ||
                (app.IsRenewKyc && app.RiskUpdateApprove.Status != IdentityStatus.Completed) ||
                (IsThaiInvestor(app.Nationality) && ndidStatus != NdidStatusCode.Success) ||
                app.KnowledgeTest.Status != KnowledgeTestStatus.Completed
                )
            {
                _logger
                    .ForContext("IsInvestorUpdated", app.IsInvestorUpdated)
                    .ForContext("ApplicationState", app.State)
                    //.ForContext("FatcaIsVerified", app.Fatca.IsVerified)
                    .ForContext("DOPA", app.Dopa, true)
                    .ForContext("LED", app.Led, true)
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .ForContext("Risk Level 3", app.RiskLevel3, true)
                    .ForContext("RiskUpdateApprove", app.RiskUpdateApprove, true)
                    .ForContext("IdentityThirdParty Ndid Status", ndidStatus, true)
                    .ForContext("KnowledgeTest Status", app.KnowledgeTest.Status, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            }

            await _mediator.Send(new UpdateExchangeInvestorCommand
            {
                Application = app
            }, cancellationToken);

            await UpdateInvestorV2Async(app, cancellationToken);

            return new CompleteKycApplicationCommandResult { IsSuccess = true };
        }

        private async Task<CompleteKycApplicationCommandResult> HandleCompleteKycApplicationWithOutNdid(CompleteKycApplicationCommand request, CancellationToken cancellationToken)
        {

            var app = await _kycRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            // For foreigner
            if (!IsThaiInvestor(app.Nationality))
            {
                return await HandleCompleteKycApplicationForForeigners(request, app, cancellationToken);
            }

            if (app.Dopa is null ||
                app.Led is null ||
                app.MatiVerification is null ||
                app.ComplyAdvantage is null ||
                app.RiskLevel3 is null)
            {
                _logger
                    .ForContext("DOPA", app.Dopa, true)
                    .ForContext("LED", app.Led, true)
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .ForContext("Risk Level 3", app.RiskLevel3, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            };

            /* 
             * Note that there is a possibility that app.IsInvestorUpdated gets updated to true by other processes. 
             * Then the renew KYC application is unable to be completed. 
             * So, assigning app.IsInvestorUpdated to false when app.IsRenewKyc is true
             */
            app.IsInvestorUpdated = app.IsRenewKyc ? false : app.IsInvestorUpdated;
            var ndidStatus = app?.IdentityThirdParty?.Ndid?.Status ?? 1;

            if (//app.IsInvestorUpdated ||
                //!app.Fatca.IsVerified ||
                (app.Dopa.Status != IdentityStatus.Completed && app.Dopa.Status != IdentityStatus.NotRequired) ||
                (app.Led.Status != IdentityStatus.Completed && app.Led.Status != IdentityStatus.NotRequired) ||
                (app.AccreditedInvestorStatus != IdentityStatus.Completed && app.AccreditedInvestorStatus != IdentityStatus.NotRequired) ||
                app.MatiVerification.Status != IdentityStatus.Completed ||
                app.ComplyAdvantage.Status != IdentityStatus.Completed ||
                app.RiskLevel3.Status != IdentityStatus.Completed ||
                (app.IsRenewKyc && app.RiskUpdateApprove.Status != IdentityStatus.Completed)
                )
            {
                _logger
                    .ForContext("IsInvestorUpdated", app.IsInvestorUpdated)
                    .ForContext("ApplicationState", app.State)
                    //.ForContext("FatcaIsVerified", app.Fatca.IsVerified)
                    .ForContext("DOPA", app.Dopa, true)
                    .ForContext("LED", app.Led, true)
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .ForContext("Risk Level 3", app.RiskLevel3, true)
                    .ForContext("RiskUpdateApprove", app.RiskUpdateApprove, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            }

            await _mediator.Send(new UpdateExchangeInvestorCommand
            {
                Application = app
            }, cancellationToken);

            await UpdateInvestorV2Async(app, cancellationToken);

            return new CompleteKycApplicationCommandResult { IsSuccess = true };
        }

      
        private async Task<CompleteKycApplicationCommandResult> HandleCompleteKycApplicationForForeigners(CompleteKycApplicationCommand request, KycApplication app, CancellationToken cancellationToken)
        {
            if (app.NewForeignerRegister != null)
            {
                return await HandleCompleteKycApplicationForNewForeignerRegister(request, app, cancellationToken);
            } else
            {
                return await HandleCompleteKycApplicationForExistingForeigner(request, app, cancellationToken);
            }
        }

        /*
       * New Non thai register customer verification checks following have to pass before approve KYC 
          Mati
          Comply advantage (CA)
          Accredited - only when nationality is american
          NFC /Non-NFC (NewForeignerReister.DocumentVerificationStatus
          Knowledge Test (Test)
          Risk level - Note that if user fail to Risk 3 will be pending for upper level to approve 
       */
        private async Task<CompleteKycApplicationCommandResult> HandleCompleteKycApplicationForNewForeignerRegister(CompleteKycApplicationCommand request, KycApplication app, CancellationToken cancellationToken)
        {
            if (app.MatiVerification is null ||
                app.ComplyAdvantage is null ||
                app.NewForeignerRegister is null ||
                app.KnowledgeTest is null)
            {
                _logger
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .ForContext("NewForeignerRegister", app.NewForeignerRegister, true)
                    .ForContext("KnowledgeTest", app.KnowledgeTest, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            };

            app.IsInvestorUpdated = app.IsRenewKyc ? false : app.IsInvestorUpdated;

            if (
                app.MatiVerification.Status != IdentityStatus.Completed ||
                app.ComplyAdvantage.Status != IdentityStatus.Completed ||
                (IsAmericanInvestor(app.Nationality) && app.AccreditedInvestorStatus != IdentityStatus.Completed && app.AccreditedInvestorStatus != IdentityStatus.NotRequired) ||
                app.NewForeignerRegister.DocumentVerificationStatus != ForeignerDocumentVerificationStatus.Completed ||
                app.KnowledgeTest.Status != KnowledgeTestStatus.Completed ||
                (app.RiskLevel3 != null && app.RiskLevel3.RiskLevel == 3 && app.RiskLevel3.Status != IdentityStatus.Completed) ||
                (app.IsRenewKyc && app.RiskUpdateApprove.Status != IdentityStatus.Completed)
                )
            {
                _logger
                    .ForContext("IsInvestorUpdated", app.IsInvestorUpdated)
                    .ForContext("ApplicationState", app.State)
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .ForContext("Nationality", app.Nationality, true)
                    .ForContext("AccreditedInvestorStatus", app.AccreditedInvestorStatus, true)
                    .ForContext("NewForeignerRegister", app.NewForeignerRegister, true)
                    .ForContext("KnowledgeTest Status", app.KnowledgeTest.Status, true)
                    .ForContext("Risk Level 3", app.RiskLevel3, true)
                    .ForContext("RiskUpdateApprove", app.RiskUpdateApprove, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            }

            await _mediator.Send(new UpdateExchangeInvestorCommand
            {
                Application = app
            }, cancellationToken);

            await UpdateInvestorV2Async(app, cancellationToken);

            return new CompleteKycApplicationCommandResult { IsSuccess = true };
        }

        private async Task<CompleteKycApplicationCommandResult> HandleCompleteKycApplicationForExistingForeigner(CompleteKycApplicationCommand request, KycApplication app, CancellationToken cancellationToken)
        {
            if (app.MatiVerification is null ||
                app.ComplyAdvantage is null 
                )
            {
                _logger
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            };

            app.IsInvestorUpdated = app.IsRenewKyc ? false : app.IsInvestorUpdated;

            if (
                app.MatiVerification.Status != IdentityStatus.Completed ||
                app.ComplyAdvantage.Status != IdentityStatus.Completed ||
                (IsAmericanInvestor(app.Nationality) && app.AccreditedInvestorStatus != IdentityStatus.Completed && app.AccreditedInvestorStatus != IdentityStatus.NotRequired) ||
                (app.RiskLevel3 != null && app.RiskLevel3.RiskLevel == 3 && app.RiskLevel3.Status != IdentityStatus.Completed) ||
                (app.IsRenewKyc && app.RiskUpdateApprove.Status != IdentityStatus.Completed)
                )
            {
                _logger
                    .ForContext("IsInvestorUpdated", app.IsInvestorUpdated)
                    .ForContext("ApplicationState", app.State)
                    .ForContext("Mati", app.MatiVerification, true)
                    .ForContext("ComplyAdvantage", app.ComplyAdvantage, true)
                    .ForContext("Nationality", app.Nationality, true)
                    .ForContext("AccreditedInvestorStatus", app.AccreditedInvestorStatus, true)
                    .ForContext("Risk Level 3", app.RiskLevel3, true)
                    .ForContext("RiskUpdateApprove", app.RiskUpdateApprove, true)
                    .Warning("Complete application evaluation failed - {Id}", request.ApplicationId);
                return new CompleteKycApplicationCommandResult { IsSuccess = false };
            }

            await _mediator.Send(new UpdateExchangeInvestorCommand
            {
                Application = app
            }, cancellationToken);

            await UpdateInvestorV2Async(app, cancellationToken);

            return new CompleteKycApplicationCommandResult { IsSuccess = true };
        }

        private async Task UpdateInvestorV2Async(KycApplication app, CancellationToken cancellationToken)
        {
            try
            {
                var oktaId = app.OktaId;
                var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == oktaId), cancellationToken)).FirstOrDefault();

                if (investorV2 != null)
                {
                    investorV2.IdentityThirdParty = app.IdentityThirdParty;
                    investorV2.KnowledgeTest = app.KnowledgeTest;

                    var accounts = await _apexService.GetAccountInfosAsync(oktaId);
                    var account = accounts.FirstOrDefault();
                    _logger.Information("invertorItem is not null for app id {Id} and verification level {VerificationLevel}", app.Id, account?.VerificationLevel);
                    investorV2.ApexPrimaryAccountVerificationLevel = account?.VerificationLevel ?? app.CurrentVerificationLevel;

                    await _investorV2Repository.UpdateEntityAsync(investorV2);
                    _logger.Information("invertorItem is not null for app id {Id} and ApexPrimaryAccountVerificationLevel {ApexPrimaryAccountVerificationLevel}", app.Id, investorV2.ApexPrimaryAccountVerificationLevel);
                }
            }
            catch (Exception exception)
            {
                _logger.Error(exception, "UpdateInvestorV2Async exception", exception.Message);
            }
        }

        private bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
           string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase) ||
           string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);

        private bool IsAmericanInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
           string.Equals(model.English, "USA", StringComparison.InvariantCultureIgnoreCase) ||
           string.Equals(model.English, "United States of America", StringComparison.InvariantCultureIgnoreCase) ||
           string.Equals(model.English, "America", StringComparison.InvariantCultureIgnoreCase) ||
           string.Equals(model.English, "American", StringComparison.InvariantCultureIgnoreCase) ||
           string.Equals(model.English, "United States", StringComparison.InvariantCultureIgnoreCase);

    }
}
