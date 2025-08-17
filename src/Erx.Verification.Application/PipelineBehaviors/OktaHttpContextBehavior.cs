using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using ERX;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.PipelineBehaviors
{
    internal class OktaHttpContextBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : OktaHttpContextRequest, IRequest<TResponse>
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly IExchangeRepository<Investor> _exchangeRepository;
        private readonly ICache _cache;

        public OktaHttpContextBehavior(
            IHttpContextAccessor httpContext,
            IExchangeRepository<Investor> exchangeRepository,
            ICache cache)
        {
            _httpContext = httpContext;
            _exchangeRepository = exchangeRepository;
            _cache = cache;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            var oktaId = _httpContext.HttpContext.User.Claims.FirstOrDefault(e => e.Type == "uid")?.Value;
            request.OktaId = string.IsNullOrWhiteSpace(request.OktaId) ? oktaId : request.OktaId;
            if (string.IsNullOrWhiteSpace(request.OktaId))
            {
                return await next();
            }
            var key = $"{nameof(OktaHttpContextBehavior<TRequest, TResponse>)}.{oktaId}";
            var cachedInvestor = await _cache.GetRecordAsync<Investor>(key);
            var investor = cachedInvestor ??
                                 (await _exchangeRepository.QueryDefinitionAsync(e => e.Where(
                                         f => f.OktaId == request.OktaId),
                                     cancellationToken))
                                 .FirstOrDefault();

            request.InvestorId = investor?.Id;
            if (string.IsNullOrWhiteSpace(request.InvestorId)) return await next();
            var id = Uuid.Parse(request.InvestorId);
            request.InvestorGuid = id.ToGuid().ToString("N");
            if (cachedInvestor is null)
            {
                await _cache.SetRecordAsync(key, investor, TimeSpan.FromMinutes(30));
            }
            return await next();
        }
    }
}
