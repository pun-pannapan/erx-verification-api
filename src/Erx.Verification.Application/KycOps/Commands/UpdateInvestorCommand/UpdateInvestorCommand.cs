using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Serilog;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdateReKycDuplicateCommand
{
    public class UpdateInvestorCommand : IRequest<UpdateInvestorCommandResult>
    {
        public string Id { get; set; }
        public bool IsKnowledgeTestCompleted { get; set; }
    }

    internal class UpdateInvestorCommandHandler : IRequestHandler<UpdateInvestorCommand, UpdateInvestorCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<InvestorV2> _exchangeRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly ILogger _logger;

        public UpdateInvestorCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<InvestorV2> exchangeRepository,
            IDateTimeProvider dateTimeProvider,
            ILogger logger,
            IMediator mediator)
        {
            _kycRepository = kycRepository;
            _exchangeRepository = exchangeRepository;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<UpdateInvestorCommandResult> Handle(UpdateInvestorCommand request, CancellationToken cancellationToken)
        {
            var investor = await _exchangeRepository.GetEntityByIdAsync(request.Id);
            if (investor == null)
            {
                return new UpdateInvestorCommandResult();
            }
            _logger.Information($"UpdateInvestorCommandHandler investor {investor.Id}");

            KycApplication application = (await _kycRepository.QueryDefinitionAsync(e => e.Where(a =>
                                a.Investor != null
                                && a.Investor.Id == investor.Id), cancellationToken)).FirstOrDefault();
            KnowledgeTest knowledgeTest = new KnowledgeTest()
            {
                Status = request.IsKnowledgeTestCompleted ? KnowledgeTestStatus.Completed : KnowledgeTestStatus.Unfinished,
                IsKnowledgeTestCompleted = request.IsKnowledgeTestCompleted,
                LastUpdateDateTime = _dateTimeProvider.UtcNow,
            };
            //update both Kyc and investorv2 table
            investor.KnowledgeTest = knowledgeTest;
            await _exchangeRepository.UpdateEntityAsync(investor);
            if (application != null)
            {
                _logger.Information($"UpdateInvestorCommandHandler application.RiskLevel3?.RiskLevel {application.RiskLevel3?.RiskLevel}");
                application.KnowledgeTest = knowledgeTest;
                await _kycRepository.UpdateEntityAsync(application);
            }
            return new UpdateInvestorCommandResult();
        }

    }
}
