using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CreateReKycApplicationCommand
{
    public class CreateReKycApplicationCommand : IRequest<CreateReKycApplicationCommandResult>
    {
        public string DateTime { get; set; }
        public string OktaId { get; set; }
    }

    internal class CreateReKycApplicationCommandHandler : IRequestHandler<CreateReKycApplicationCommand, CreateReKycApplicationCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorV2> _exchangeRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly IApexService _apexService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public CreateReKycApplicationCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<InvestorV2> exchangeRepository,
            IDateTimeProvider dateTimeProvider,
            IMediator mediator,
            IApexService apexService,
            IEmailService emailService,
            IConfiguration configuration,
            ILogger logger)
        {
            _kycRepository = kycRepository;
            _investorRepository = investorRepository;
            _exchangeRepository = exchangeRepository;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
            _apexService = apexService;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<CreateReKycApplicationCommandResult> Handle(CreateReKycApplicationCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.TryParse(request.DateTime, out var d)
                ? d
                : _dateTimeProvider.UtcNow;
            var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                    !f.IsCorporate &&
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
                .Where(e => (e.SuitabilityTest!.NextTestDate!.Value - datetime).Days <= 30)
                .Select(e => new
                {
                    RemainingDays = (e.SuitabilityTest!.NextTestDate!.Value - datetime).Days,
                    NextTestDate = e.SuitabilityTest!.NextTestDate!.Value.DateTime,
                    InvestorId = Uuid.Parse(e.Id).ToGuid().ToString("N"),
                    OktaId = e.OktaId,
                    Investor = e
                })
                .ToList();

            if (!dueInvestors.Any()) return new CreateReKycApplicationCommandResult();

            var applicationList = (await _kycRepository.QueryDefinitionAsync(e => e.Where(f =>
                    !(f.State == KycState.Completed || f.State == KycState.Rejected)),
                cancellationToken)).GroupBy(g => g.InvestorId).Select(s => s.FirstOrDefault());

            var applications = applicationList.ToDictionary(k => k.InvestorId);

            var oktaIds = applications.Values.Select(x => x.OktaId).ToArray();

            var investorV2 = (await _exchangeRepository.QueryDefinitionAsync(q =>
                q.Where(x => oktaIds.Contains(x.OktaId))
            , cancellationToken)).ToList();


            var pendingCreateInvestors = dueInvestors
                .Where(e => !applications.ContainsKey(e.InvestorId))
                .Select(e => e)
                .ToList();

            var pendingApplications = await _mediator.Send(new MapInvestorToKycApplicationCommand.MapInvestorToKycApplicationCommand
            {
                Investors = pendingCreateInvestors.Select(e => e.Investor).ToList()
            }, cancellationToken);

            foreach (var app in pendingApplications.Applications)
            {
                await _kycRepository.CreateEntityAsync(app);

                var i = pendingCreateInvestors.FirstOrDefault(e => e.OktaId == app.OktaId);
                if (i is null) continue;
                await _emailService.SendReKycNotificationEmailAsync(app.EmailAddress, i.NextTestDate);
            }

            var remindInvestors = dueInvestors.Where(e => e.RemainingDays == 7).Select(e => e).ToList();
            foreach (var i in remindInvestors)
            {
                if (!applications.TryGetValue(i.InvestorId, out var app)) continue;
                await _emailService.SendReKycNotificationEmailAsync(app.EmailAddress, i.NextTestDate);
            }

            if (request.OktaId is null)
            {
                var expiredInvestors = dueInvestors
                    .Where(e => e.RemainingDays <= 0)
                    .Select(e => e)
                    .ToArray();
                foreach (var expiredInvestor in expiredInvestors)
                {
                    if (!applications.TryGetValue(expiredInvestor.InvestorId, out var app)) continue;
                    var investerItem = investorV2.FirstOrDefault(x => x.OktaId == expiredInvestor.OktaId);
                    await BlockUserActivityAsync(expiredInvestor.OktaId, app, investerItem);
                }
            }
            else
            {
                foreach (var expiredInvestor in dueInvestors)
                {
                    if (!applications.TryGetValue(expiredInvestor.InvestorId, out var app)) continue;
                    var investerItem = investorV2.FirstOrDefault(x => x.OktaId == expiredInvestor.OktaId);
                    await BlockUserActivityAsync(expiredInvestor.OktaId, app, investerItem);
                }
            }

            return new CreateReKycApplicationCommandResult();
        }

        private async Task BlockUserActivityAsync(string id, KycApplication app, InvestorV2 invertorItem)
        {
            try
            {
                var accounts = await _apexService.GetAccountInfosAsync(id);
                var account = accounts?.FirstOrDefault();

                if (account is null)
                {
                    return;
                }

                var verificationLevelBlocked = int.Parse(_configuration["Apex:VerificationLevelBlocked"]);

                if (account.VerificationLevel == 0 || account.VerificationLevel == verificationLevelBlocked || account.VerificationLevel == 999)
                {
                    return;
                }

                app.CurrentVerificationLevel = account.VerificationLevel;

                if (invertorItem is not null)
                {
                    _logger.Information("invertorItem is not null for OktaId: {Id}.", id);
                    invertorItem.ApexPrimaryAccountVerificationLevel = verificationLevelBlocked; // Verification Level displayed in OneCircle
                    await _exchangeRepository.UpdateEntityAsync(invertorItem);
                }
                else
                {
                    _logger.Information("invertorItem is null for OktaId: {Id}.", id);
                }

                await _kycRepository.UpdateEntityAsync(app);

                // Verification Level in AlphaPoint
                account.VerificationLevel = verificationLevelBlocked;
                await _apexService.UpdateAccountInfoAsync(account);
                await _apexService.CancelAllOrdersAsync(account.AccountId);
            }
            catch (Exception ex)
            {
                _logger.Error("Error updating invertorItem: {ErrorMessage}", ex.Message);
            }
        }
    }
}
