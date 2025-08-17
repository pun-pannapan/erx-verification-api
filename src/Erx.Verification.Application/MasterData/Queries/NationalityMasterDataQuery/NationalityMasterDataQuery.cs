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

namespace Erx.Verification.Application.MasterData.Queries.NationalityMasterDataQuery
{
    public class NationalityMasterDataQuery : IRequest<List<NationalityMasterDataQueryResult>>
    {
        public string Id { get; set; }
        public bool Deleted { get; set; }
    }

    internal class NationalityMasterDataQueryHandler : IRequestHandler<NationalityMasterDataQuery, List<NationalityMasterDataQueryResult>>
    {
        private readonly IMasterDataRepository<NationalityMasterData> _repository;
        private readonly IMapper _mapper;
        private readonly ICache _cache;

        public NationalityMasterDataQueryHandler(IMasterDataRepository<NationalityMasterData> repository, IMapper mapper, ICache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<List<NationalityMasterDataQueryResult>> Handle(NationalityMasterDataQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(NationalityMasterDataQueryHandler)}";
            var data = new List<NationalityMasterData>();

            switch (await _cache.KeyExistsAsync(key))
            {
                case true:
                    data = await _cache.GetRecordAsync<List<NationalityMasterData>>(key);
                    break;
                case false:
                    data = (await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Nationality),
                        cancellationToken)).ToList();
                    await _cache.SetRecordAsync(key, data, TimeSpan.FromMinutes(30));
                    break;
            };

            return !string.IsNullOrWhiteSpace(request.Id)
                ? _mapper.Map<List<NationalityMasterDataQueryResult>>(data.Where(e => e.Id == request.Id))
                : _mapper.Map<List<NationalityMasterDataQueryResult>>(request.Deleted
                    ? data
                    : data.Where(e => !e.IsDeleted));
        }
    }
}
