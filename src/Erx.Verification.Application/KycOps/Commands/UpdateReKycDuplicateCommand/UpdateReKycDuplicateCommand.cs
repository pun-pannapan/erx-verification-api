using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdateReKycDuplicateCommand
{
    public class UpdateReKycDuplicateCommand : IRequest<UpdateReKycDuplicateCommandResult>
    {
        public string OktaId { get; set; }
    }

    internal class UpdateReKycDuplicateCommandHandler : IRequestHandler<UpdateReKycDuplicateCommand, UpdateReKycDuplicateCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorV2> _exchangeRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly IApexService _apexService;
        private readonly IEmailService _emailService;

        public UpdateReKycDuplicateCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<InvestorV2> exchangeRepository,
            IDateTimeProvider dateTimeProvider,
            IMediator mediator,
            IApexService apexService,
            IEmailService emailService)
        {
            _kycRepository = kycRepository;
            _investorRepository = investorRepository;
            _exchangeRepository = exchangeRepository;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
            _apexService = apexService;
            _emailService = emailService;
        }

        public async Task<UpdateReKycDuplicateCommandResult> Handle(UpdateReKycDuplicateCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.UtcNow;
            var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                    !f.IsCorporate &&
                    !f.IsRejectEmailSent &&
                    f.AccountOpenedDate != null &&
                    f.AccountClosedDate == null &&
                    f.RejectReason == null &&
                    f.SuitabilityTest != null &&
                    f.SuitabilityTest.NextTestDate != null &&
                    f.OktaId == request.OktaId),
                cancellationToken);
            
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

            if (!dueInvestors.Any()) return new UpdateReKycDuplicateCommandResult();
      
            var applications = (await _kycRepository.QueryDefinitionAsync(e => e.Where(f =>
                    !(f.State == KycState.Completed || f.State == KycState.Rejected)),
                cancellationToken)).ToDictionary(k => k.InvestorId);

            var investorIds = applications.Select(x => x.Key).ToArray();

            var investorV2 = (await _exchangeRepository.QueryDefinitionAsync(q =>
                q.Where(x => investorIds.Contains(x.Id)
            ), cancellationToken)).ToList();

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

            foreach (var expiredInvestor in dueInvestors)
            {
                if (!applications.TryGetValue(expiredInvestor.InvestorId, out var app)) continue;
                var investerItem = investorV2.FirstOrDefault(x => x.Id == app.InvestorId);
                await BlockUserActivityAsync(expiredInvestor.OktaId, app, investerItem);
            }

            return new UpdateReKycDuplicateCommandResult();
        }

        private async Task BlockUserActivityAsync(string id, KycApplication app, InvestorV2 invertorItem)
        {
            var accounts = await _apexService.GetAccountInfosAsync(id);
            var account = accounts?.FirstOrDefault();
            if (account is null || account.VerificationLevel is 0 or 98 or 999) return;

            app.CurrentVerificationLevel = account.VerificationLevel;

            if (invertorItem is not null)
            {
                invertorItem.ApexPrimaryAccountVerificationLevel = account.VerificationLevel;
                await _exchangeRepository.UpdateEntityAsync(invertorItem);
            }

            await _kycRepository.UpdateEntityAsync(app);

            account.VerificationLevel = 98;
            await _apexService.UpdateAccountInfoAsync(account);

            await _apexService.CancelAllOrdersAsync(account.AccountId);
        }
    }
}
