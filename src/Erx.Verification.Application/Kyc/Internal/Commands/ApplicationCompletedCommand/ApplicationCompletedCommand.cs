using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.QueueObjects;
using ERX;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using SuitabilityTest = ERX.Axis.Data.SuitabilityTest;

namespace Erx.Verification.Application.Kyc.Internal.Commands.ApplicationCompletedCommand;

public class ApplicationCompletedCommand : IRequest<ApplicationCompletedCommandResult>
{
    public string ApplicationId { get; set; }
}

internal class ApplicationCompletedCommandHandler : IRequestHandler<ApplicationCompletedCommand, ApplicationCompletedCommandResult>
{
    private readonly IExchangeRepository<Investor> _investorRepository;
    private readonly IVerificationRepository<KycApplication> _repository;
    private readonly IMediator _mediator;
    private readonly IBackgroundQueueService<IdentityCheckModel> _identityCheckService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ApplicationCompletedCommandHandler(
        IExchangeRepository<Investor> investorRepository,
        IVerificationRepository<KycApplication> repository,
        IMediator mediator,
        IBackgroundQueueService<IdentityCheckModel> identityCheckService,
        IDateTimeProvider dateTimeProvider)
    {
        _investorRepository = investorRepository;
        _repository = repository;
        _mediator = mediator;
        _identityCheckService = identityCheckService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<ApplicationCompletedCommandResult> Handle(ApplicationCompletedCommand request, CancellationToken cancellationToken)
    {
        var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

        application.SubmittedDateTime = _dateTimeProvider.UtcNow;

        // American needs to verify accredit documents
        application.AccreditedInvestorStatus = application.Nationality.IsAmerican
            ? IdentityStatus.NotStarted
            : IdentityStatus.NotRequired;

        await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
        {
            Application = application,
            NextState = KycState.PendingExternalEvaluation.ToString()
        }, cancellationToken);

        await _identityCheckService.EnqueueAsync(new IdentityCheckModel
        {
            ApplicationId = request.ApplicationId
        }, cancellationToken);

        var id = Uuid.Parse(Guid.Parse(application.InvestorId));
        var investor = await _investorRepository.GetEntityByIdAsync(id);

        if (application.IsRenewKyc)
        {
            investor.SuitabilityTest.NextTestDate = investor.SuitabilityTest.NextTestDate!.Value.AddYears(1);
        }

        investor.SuitabilityTest ??= new SuitabilityTest
        {
            NextTestDate = _dateTimeProvider.UtcNow.AddYears(1)
        };
        investor.IsSubmitConfirmed = true;
        investor.IsKycCompleted = true;
        await _investorRepository.UpdateEntityAsync(investor);

        return new ApplicationCompletedCommandResult();
    }
}
