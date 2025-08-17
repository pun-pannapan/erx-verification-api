using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetStateQuery
{
    public class GetStateQuery : OktaHttpContextRequest, IRequest<GetStateQueryResult>
    {
    }

    internal class GetStateQueryHandler : IRequestHandler<GetStateQuery, GetStateQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _verificationRepository;
        private readonly IExchangeRepository<Investor> _exchangeRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IHttpContextAccessor _httpContext;
        private readonly ICache _cache;

        public GetStateQueryHandler(
            IVerificationRepository<KycApplication> verificationRepository,
            IDateTimeProvider dateTimeProvider,
            IHttpContextAccessor httpContext,
            ICache cache,
            IExchangeRepository<Investor> exchangeRepository)
        {
            _verificationRepository = verificationRepository;
            _dateTimeProvider = dateTimeProvider;
            _httpContext = httpContext;
            _cache = cache;
            _exchangeRepository = exchangeRepository;
        }

        public async Task<GetStateQueryResult> Handle(GetStateQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(GetStateQueryHandler)}.{request.InvestorGuid}";
            var applicationId = await _cache.KeyExistsAsync(key) ? await _cache.GetRecordAsync<string>(key) : null;
            var application = string.IsNullOrEmpty(applicationId)
                ? (await _verificationRepository.QueryDefinitionAsync(e =>
                        e.Where(f => f.InvestorId == request.InvestorGuid)
                            .OrderByDescending(f => f.LastUpdateDateTime),
                    cancellationToken)).FirstOrDefault()
                : await _verificationRepository.GetEntityByIdAsync(applicationId);

            if (application is not null)
            {
                await _cache.SetRecordAsync(key, application.Id, TimeSpan.FromMinutes(10));
                return new GetStateQueryResult
                {
                    ApplicationId = application.Id,
                    State = application.State
                };
            }

            var investor = await _exchangeRepository.GetEntityByIdAsync(request.InvestorId);
            var datetime = _dateTimeProvider.UtcNow;
            application = new KycApplication
            {
                Id = Guid.NewGuid().ToString("N"),
                EmailAddress = _httpContext.HttpContext.User.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier)?.Value,
                InvestorId = request.InvestorGuid,
                LastUpdateDateTime = datetime,
                CreatedDateTime = datetime,
                State = KycState.NotStarted,
                OktaId = request.OktaId,
                MobilePhone = investor?.MobilePhone?.Text
            };
            await _verificationRepository.CreateEntityAsync(application);
            await _cache.SetRecordAsync(key, application.Id, TimeSpan.FromMinutes(10));
            return new GetStateQueryResult
            {
                ApplicationId = application.Id,
                State = application.State
            };
        }
    }
}
