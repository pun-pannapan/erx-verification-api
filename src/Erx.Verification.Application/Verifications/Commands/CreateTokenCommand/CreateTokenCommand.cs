using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Verification;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Verifications.Commands.CreateTokenCommand
{
    public class CreateTokenCommand : OktaHttpContextRequest, IRequest<CreateTokenCommandResult>
    {
    }

    internal class CreateTokenCommandHandler : IRequestHandler<CreateTokenCommand, CreateTokenCommandResult>
    {
        private readonly ICache _cache;
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IOptions<CreateTokenOptions> _options;
        private readonly IDateTimeProvider _dateTimeProvider;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public CreateTokenCommandHandler(
            ICache cache,
            IExchangeRepository<VerificationModel> repository,
            IOptions<CreateTokenOptions> options,
            IDateTimeProvider dateTimeProvider)
        {
            _cache = cache;
            _repository = repository;
            _options = options;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<CreateTokenCommandResult> Handle(CreateTokenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await SemaphoreSlim.WaitAsync(cancellationToken);
                var key = $"{nameof(CacheKey.VerificationToken)}.{request.InvestorId}";
                if (await _cache.KeyExistsAsync(key))
                {
                    throw new TokenIssuedException();
                }

                var query = await _repository.QueryDefinitionAsync(e => e.Where(
                        f => f.InvestorId == request.InvestorId),
                    cancellationToken);
                var verifications = query.ToList();
                if (verifications.Any(e => e.Status == VerificationStatus.Approved))
                {
                    throw new VerificationCompletedException();
                }
                if (verifications.Any(e => e.Status == VerificationStatus.Pending))
                {
                    throw new VerificationIncompleteOrPendingException();
                }

                var token = verifications.FirstOrDefault(e => e.Status is not VerificationStatus.Rejected)?.Token
                            ?? Guid.NewGuid().ToString("N");
                await _cache.SetRecordAsync(key, token, TimeSpan.FromMinutes(_options.Value.TokenExpireMinutes));
                var expiresDateTime = _dateTimeProvider.UtcNow.Add(TimeSpan.FromMinutes(_options.Value.TokenExpireMinutes));
                return new CreateTokenCommandResult
                {
                    ExpiresDateTime = expiresDateTime,
                    Token = token
                };
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }
    }
}
