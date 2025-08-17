using Erx.Verification.Application.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.ApiKey.Commands.CreateApiKeyCommand
{
    public class CreateApiKeyCommand : IRequest<CreateApiKeyCommandResult>
    {
        public string Name { get; set; }
    }

    internal class CreateApiKeyCommandHandler : IRequestHandler<CreateApiKeyCommand, CreateApiKeyCommandResult>
    {
        private readonly ISecRepository<Domain.Models.Sec.ApiKey> _apiKeyRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateApiKeyCommandHandler(ISecRepository<Domain.Models.Sec.ApiKey> apiKeyRepository, IDateTimeProvider dateTimeProvider)
        {
            _apiKeyRepository = apiKeyRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<CreateApiKeyCommandResult> Handle(CreateApiKeyCommand request, CancellationToken cancellationToken)
        {
            var apiKey = new Domain.Models.Sec.ApiKey
            {
                Id = Guid.NewGuid().ToString("N"),
                CreatedDateTime = _dateTimeProvider.UtcNow,
                IsDeleted = false,
                LastActivityDateTime = null,
                Name = request.Name
            };

            await _apiKeyRepository.CreateEntityAsync(apiKey);

            return new CreateApiKeyCommandResult
            {
                Name = request.Name,
                ApiKey = apiKey.Id,
                CreatedDateTime = apiKey.CreatedDateTime
            };
        }
    }
}
