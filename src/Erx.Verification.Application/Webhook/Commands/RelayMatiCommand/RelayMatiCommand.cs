using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Webhook.Commands.RelayMatiCommand
{
    public class RelayMatiCommand : IRequest<RelayMatiCommandResult>
    {
        public string Body { get; set; }
    }

    internal class RelayMatiCommandHandler : IRequestHandler<RelayMatiCommand, RelayMatiCommandResult>
    {
        private readonly IMatiService _matiService;
        private readonly IJsonSerializer _jsonSerializer;

        public RelayMatiCommandHandler(IMatiService matiService, IJsonSerializer jsonSerializer)
        {
            _matiService = matiService;
            _jsonSerializer = jsonSerializer;
        }

        public async Task<RelayMatiCommandResult> Handle(RelayMatiCommand request, CancellationToken cancellationToken)
        {
            if (!_matiService.IsValidRequest(request.Body) ||
                !_jsonSerializer.TryDeserialize<MatiWebhook>(request.Body, out var data) ||
                data?.Metadata is null ||
                !string.IsNullOrWhiteSpace(data.Metadata.ApplicationId) ||
                data.Metadata.Environment == "Local")
                return new RelayMatiCommandResult { IsRelayed = false };

            var result = await _matiService.RelayMessageAsync(request.Body);
            return new RelayMatiCommandResult { IsRelayed = result };
        }
    }
}
