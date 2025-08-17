using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Webhook.Commands.MatiCommand
{
    public class MatiCommand : IRequest<MatiCommandResult>
    {
        public string Body { get; set; }
    }

    internal class MatiCommandHandler : IRequestHandler<MatiCommand, MatiCommandResult>
    {
        private readonly IMatiService _matiService;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IBackgroundQueueService<IdentityCheckModel> _channel;

        public MatiCommandHandler(
            IMatiService matiService,
            IVerificationRepository<KycApplication> repository,
            IJsonSerializer jsonSerializer,
            IBackgroundQueueService<IdentityCheckModel> channel)
        {
            _matiService = matiService;
            _repository = repository;
            _jsonSerializer = jsonSerializer;
            _channel = channel;
        }

        public async Task<MatiCommandResult> Handle(MatiCommand request, CancellationToken cancellationToken)
        {
            if (!_matiService.IsValidRequest(request.Body) ||
                !_jsonSerializer.TryDeserialize<MatiWebhook>(request.Body, out var data) ||
                data?.Metadata is null ||
                string.IsNullOrWhiteSpace(data.Metadata.ApplicationId) ||
                string.IsNullOrWhiteSpace(data.Metadata.MatiReferenceId))
            {
                // support legacy webhook
                return new MatiCommandResult();
            }

            if (data.EventName is not ("verification_updated" or "verification_completed"))
            {
                return new MatiCommandResult { IsUpdated = true };
            }

            var app = await _repository.GetEntityByIdAsync(data.Metadata.ApplicationId);

            if (app.MatiVerification.Status is not IdentityStatus.Completed)
            {
                var matiReference = app.MatiVerification?.References?.FirstOrDefault(e => e.MatiReferenceId == data.Metadata.MatiReferenceId);
                if (matiReference is null) return new MatiCommandResult();

                matiReference.Webhooks ??= new List<MatiWebhook>();
                matiReference.Webhooks.Add(data);
                app.MatiVerification.Status = data.IdentityStatus == "verified"
                    ? IdentityStatus.Completed
                    : IdentityStatus.InvalidIdentity;

                await _repository.UpdateEntityAsync(app);
            }

            if (app.Dopa is null || app.Led is null || app.ComplyAdvantage is null ||
                (app.Dopa.Status != IdentityStatus.Completed && app.Dopa.Status != IdentityStatus.NotRequired) ||
                (app.Led.Status != IdentityStatus.Completed && app.Led.Status != IdentityStatus.NotRequired) ||
                app.MatiVerification.Status != IdentityStatus.Completed ||
                app.ComplyAdvantage.Status != IdentityStatus.Completed)
            {
                return new MatiCommandResult { IsUpdated = true };
            }

            await _channel.EnqueueAsync(new IdentityCheckModel
            {
                ApplicationId = app.Id
            }, cancellationToken);
            return new MatiCommandResult { IsUpdated = true };
        }
    }
}
