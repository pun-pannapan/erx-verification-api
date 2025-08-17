using AutoMapper;
using Erx.Verification.Application.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.ApiKey.Queries.GetApiKeyQuery
{
    public class GetApiKeyQuery : IRequest<GetApiKeyQueryResult>
    {
        public string ApiKey { get; set; }
    }

    internal class GetApiKeyQueryHandler : IRequestHandler<GetApiKeyQuery, GetApiKeyQueryResult>
    {
        private readonly ISecRepository<Domain.Models.Sec.ApiKey> _apiKeyRepository;
        private readonly IMapper _mapper;
        private readonly ICache _cache;

        public GetApiKeyQueryHandler(ISecRepository<Domain.Models.Sec.ApiKey> apiKeyRepository, IMapper mapper, ICache cache)
        {
            _apiKeyRepository = apiKeyRepository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<GetApiKeyQueryResult> Handle(GetApiKeyQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(GetApiKeyQueryResult)}.{request.ApiKey}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<GetApiKeyQueryResult>(key);
            }

            var apiKey = await _apiKeyRepository.GetEntityByIdAsync(request.ApiKey);
            var result = apiKey is null
                ? default
                : _mapper.Map<GetApiKeyQueryResult>(apiKey);

            await _cache.SetRecordAsync(key, result, TimeSpan.FromMinutes(30));

            return result;
        }
    }
}
