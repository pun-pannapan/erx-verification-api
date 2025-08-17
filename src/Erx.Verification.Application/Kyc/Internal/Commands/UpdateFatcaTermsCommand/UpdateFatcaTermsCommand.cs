using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateFatcaTermsCommand
{
    public class UpdateFatcaTermsCommand : UpdateKycApplicationRequest, IRequest<UpdateFatcaTermsCommandResult>
    {
        public bool IsAcceptedTermsAndConditions { get; set; }
    }

    internal class UpdateFatcaTermsCommandHandler : IRequestHandler<UpdateFatcaTermsCommand, UpdateFatcaTermsCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateFatcaTermsCommandHandler(IVerificationRepository<KycApplication> repository, IMediator mediator, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateFatcaTermsCommandResult> Handle(UpdateFatcaTermsCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            application.Fatca ??= new Fatca();
            application.Fatca.IsAcceptedTermsAndConditions = request.IsAcceptedTermsAndConditions;
            application.Fatca.AcceptedTermsAndConditionDateTime = _dateTimeProvider.UtcNow;

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateFatcaTermsCommandResult();
        }
    }
}
