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

namespace Erx.Verification.Application.MasterData.Queries.TitleDataQuery
{
    public class TitleDataQuery : IRequest<List<TitleDataQueryResult>>
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public bool Deleted { get; set; }
    }

    internal class TitleDataQueryHandler : IRequestHandler<TitleDataQuery, List<TitleDataQueryResult>>
    {
        private readonly IMasterDataRepository<TitleMasterData> _repository;
        private readonly IMapper _mapper;
        private readonly ICache _cache;

        public TitleDataQueryHandler(IMasterDataRepository<TitleMasterData> repository, IMapper mapper, ICache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<List<TitleDataQueryResult>> Handle(TitleDataQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(TitleDataQueryHandler)}";
            var data = new List<TitleMasterData>();

            switch (await _cache.KeyExistsAsync(key))
            {
                case true:
                    data = await _cache.GetRecordAsync<List<TitleMasterData>>(key);
                    break;
                case false:
                    data = (await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Title),
                        cancellationToken)).ToList();
                    await _cache.SetRecordAsync(key, data, TimeSpan.FromMinutes(30));
                    break;
            }

            var query = data.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                var title = Enum.Parse<TitleType>(request.Type, true);
                query = query.Where(e => e.TitleType == title);
            }

            if (!string.IsNullOrWhiteSpace(request.Id))
            {
                query = query.Where(e => e.Id == request.Id);
            }

            if (!request.Deleted)
            {
                query = query.Where(e => !e.IsDeleted);
            }

            return _mapper.Map<List<TitleDataQueryResult>>(query);
        }
    }
}
