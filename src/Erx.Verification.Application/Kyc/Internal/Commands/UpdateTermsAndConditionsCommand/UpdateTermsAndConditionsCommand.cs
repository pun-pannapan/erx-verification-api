using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateTermsAndConditionsCommand
{
    public class UpdateTermsAndConditionsCommand : UpdateKycApplicationRequest, IRequest<UpdateTermsAndConditionsCommandResult>
    {
    }

    internal class UpdateTermsAndConditionsCommandHandler : IRequestHandler<UpdateTermsAndConditionsCommand, UpdateTermsAndConditionsCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _verificationRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;

        public UpdateTermsAndConditionsCommandHandler(
            IVerificationRepository<KycApplication> verificationRepository,
            IDateTimeProvider dateTimeProvider,
            IMediator mediator)
        {
            _verificationRepository = verificationRepository;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
        }

        public async Task<UpdateTermsAndConditionsCommandResult> Handle(UpdateTermsAndConditionsCommand request, CancellationToken cancellationToken)
        {
            var application = await _verificationRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            application.IsAcceptedTermsAndConditions = true;
            application.AcceptedTermsAndConditionsDateTime = _dateTimeProvider.UtcNow;
            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateTermsAndConditionsCommandResult();
        }
    }
}
