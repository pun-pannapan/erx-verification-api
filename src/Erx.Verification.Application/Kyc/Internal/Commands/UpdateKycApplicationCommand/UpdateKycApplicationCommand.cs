using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateKycApplicationCommand
{
    internal class UpdateKycApplicationCommand : UpdateKycApplicationRequest, IRequest<UpdateKycApplicationCommandResult>
    {
        public KycApplication Application { get; set; }
    }

    internal class UpdateKycApplicationCommandHandler : IRequestHandler<UpdateKycApplicationCommand, UpdateKycApplicationCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _verificationRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateKycApplicationCommandHandler(
            IVerificationRepository<KycApplication> verificationRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _verificationRepository = verificationRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateKycApplicationCommandResult> Handle(UpdateKycApplicationCommand request, CancellationToken cancellationToken)
        {
            request.Application.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            request.Application.State = Enum.Parse<KycState>(request.NextState);
            await _verificationRepository.UpdateEntityAsync(request.Application);
            return new UpdateKycApplicationCommandResult();
        }
    }
}
