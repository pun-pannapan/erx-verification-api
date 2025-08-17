using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalIdCardBackCommand
{
    public class UpdateNationalIdCardBackCommand : UpdateKycApplicationRequest, IRequest<UpdateNationalIdCardBackCommandResult>
    {
        public string LaserId { get; set; }
    }

    internal class UpdateNationalIdCardBackCommandHandler : IRequestHandler<UpdateNationalIdCardBackCommand, UpdateNationalIdCardBackCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;

        public UpdateNationalIdCardBackCommandHandler(IVerificationRepository<KycApplication> repository, IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<UpdateNationalIdCardBackCommandResult> Handle(UpdateNationalIdCardBackCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            var matiReference = application.MatiVerification?.References?.FirstOrDefault(e => e.IsActive);
            application.NationalIdCard ??= new NationalIdCard();
            application.NationalIdCard.LaserId = request.LaserId;

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateNationalIdCardBackCommandResult();
        }
    }
}
