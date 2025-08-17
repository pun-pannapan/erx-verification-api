using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Queries.MasterDataQuery
{
    public class MasterDataQuery : IRequest<List<MasterDataQueryResult>>
    {
        public string Type { get; set; }
        public string Id { get; set; }
        public bool Deleted { get; set; }
    }

    internal class MasterDataQueryHandler : IRequestHandler<MasterDataQuery, List<MasterDataQueryResult>>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IMapper _mapper;
        private readonly ICache _cache;

        public MasterDataQueryHandler(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository, IMapper mapper, ICache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<List<MasterDataQueryResult>> Handle(MasterDataQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(MasterDataQueryHandler)}.{request.Type}";
            var data = new List<Domain.Models.Verification.MasterData.MasterData>();

            switch (await _cache.KeyExistsAsync(key))
            {
                case true:
                    data = await _cache.GetRecordAsync<List<Domain.Models.Verification.MasterData.MasterData>>(key);
                    break;
                case false:
                    var type = Enum.Parse<MasterDataType>(request.Type, true);
                    data = (await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == type),
                        cancellationToken)).ToList();
                    await _cache.SetRecordAsync(key, data, TimeSpan.FromMinutes(30));
                    break;
            };

            return !string.IsNullOrWhiteSpace(request.Id)
                ? _mapper.Map<List<MasterDataQueryResult>>(data.Where(e => e.Id == request.Id))
                : _mapper.Map<List<MasterDataQueryResult>>(request.Deleted
                    ? data
                    : data.Where(e => !e.IsDeleted));
        }
    }
}
