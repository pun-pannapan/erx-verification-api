using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.RejectKycApplicationCommand
{
    public class RejectKycApplicationCommand : AzureAdHttpContextRequest, IRequest<RejectKycApplicationCommandResult>
    {
        public string Id { get; set; }
        public string Reason { get; set; }
    }

    internal class RejectKycApplicationCommandHandler : IRequestHandler<RejectKycApplicationCommand, RejectKycApplicationCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IEmailService _emailService;
        private readonly IOktaService _oktaService;
        private readonly IApexService _apexService;
        private readonly IHttpClientFactory _httpClientFactory;

        public RejectKycApplicationCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> investorRepository,
            IEmailService emailService,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IOktaService oktaService,
            IApexService apexService,
            IHttpClientFactory httpClientFactory
        )
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _investorRepository = investorRepository;
            _emailService = emailService;
            _investorV2Repository = investorV2Repository;
            _oktaService = oktaService;
            _apexService = apexService;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<RejectKycApplicationCommandResult> Handle(RejectKycApplicationCommand request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.Id);

            if (app.State is not KycState.Rejected)
            {
                await _emailService.SendRejectEmailAsync(app.EmailAddress, $"{app.FirstNameEnglish} {app.LastNameEnglish}");

                app.State = KycState.Rejected;
                app.RejectReason = request.Reason;
                app.LastUpdateDateTime = _dateTimeProvider.UtcNow;
                app.LastUpdatedBy = request.Name;

                await _repository.UpdateEntityAsync(app);
            }

            var id = Uuid.Parse(Guid.Parse(app.InvestorId));
            var investor = await _investorRepository.GetEntityByIdAsync(id);
            if (investor is not null)
            {
                await _investorRepository.DeleteAsync(id, id);
            }

            var investorV2 = await _investorV2Repository.GetEntityByIdAsync(id);
            if (investorV2 is not null)
            {
                await _investorV2Repository.DeleteAsync(id, id);
            }

            await _oktaService.DeleteUserAsync(app.OktaId, cancellationToken);

            var apexUser = await _apexService.GetUserInfoAsync(app.OktaId);
            if (apexUser is not null)
            {
                apexUser.Email += apexUser.Email.Contains("_rejected") ? string.Empty : "_rejected";
                apexUser.EmailVerified = false;
                await _apexService.SetUserInfoAsync(apexUser);
            }

            var apexAccounts = await _apexService.GetAccountInfosAsync(app.OktaId, false);
            var apexAccount = apexAccounts?.FirstOrDefault();
            if (apexAccount is not null)
            {
                apexAccount.VerificationLevel = 0;
                await _apexService.UpdateAccountInfoAsync(apexAccount);
            }

            using var client = _httpClientFactory.CreateClient("ExternalKyc");
            var url = $"kyc/v1/kyc/{app.Id}/webhook";
            using var response = await client.PostAsync(url, null, cancellationToken);

            return new RejectKycApplicationCommandResult();
        }
    }
}
