using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Queries.CountryMasterDataQuery
{
    public class CountryMasterDataQuery : IRequest<List<CountryMasterDataQueryResult>>
    {
        public string Id { get; set; }
        public bool Deleted { get; set; }
    }

    internal class CountryMasterDataQueryHandler : IRequestHandler<CountryMasterDataQuery, List<CountryMasterDataQueryResult>>
    {
        private readonly IMasterDataRepository<CountryMasterData> _repository;
        private readonly IMapper _mapper;
        private readonly ICache _cache;

        public CountryMasterDataQueryHandler(IMasterDataRepository<CountryMasterData> repository, IMapper mapper, ICache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<List<CountryMasterDataQueryResult>> Handle(CountryMasterDataQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(CountryMasterDataQueryHandler)}";
            var data = new List<CountryMasterData>();

            switch (await _cache.KeyExistsAsync(key))
            {
                case true:
                    data = await _cache.GetRecordAsync<List<CountryMasterData>>(key);
                    break;
                case false:
                    data = (await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Country),
                        cancellationToken)).ToList();
                    await _cache.SetRecordAsync(key, data, TimeSpan.FromMinutes(30));
                    break;
            };

            return !string.IsNullOrWhiteSpace(request.Id)
                ? _mapper.Map<List<CountryMasterDataQueryResult>>(data.Where(e => e.Id == request.Id))
                : _mapper.Map<List<CountryMasterDataQueryResult>>(request.Deleted
                    ? data
                    : data.Where(e => !e.IsDeleted));
        }
    }
}
