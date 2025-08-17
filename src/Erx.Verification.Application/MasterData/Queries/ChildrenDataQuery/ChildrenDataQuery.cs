using AutoMapper;
using Erx.Verification.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Queries.ChildrenDataQuery
{
    public class ChildrenDataQuery : IRequest<List<ChildrenDataQueryResult>>
    {
        public string ParentId { get; set; }
        public bool Deleted { get; set; }
    }

    internal class ChildrenDataQueryHandler : IRequestHandler<ChildrenDataQuery, List<ChildrenDataQueryResult>>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IMapper _mapper;
        private readonly ICache _cache;

        public ChildrenDataQueryHandler(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository, IMapper mapper, ICache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<List<ChildrenDataQueryResult>> Handle(ChildrenDataQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(ChildrenDataQueryHandler)}.{request.ParentId}";
            var data = new List<Domain.Models.Verification.MasterData.MasterData>();

            switch (await _cache.KeyExistsAsync(key))
            {
                case true:
                    data = await _cache.GetRecordAsync<List<Domain.Models.Verification.MasterData.MasterData>>(key);
                    break;
                case false:
                    data = (await _repository.QueryDefinitionAsync(e =>
                        e.Where(x => x.ParentIds.Contains(request.ParentId)),
                        cancellationToken))
                        .ToList();
                    await _cache.SetRecordAsync(key, data, TimeSpan.FromMinutes(30));
                    break;
            };

            return request.Deleted
                ? _mapper.Map<List<ChildrenDataQueryResult>>(data)
                : _mapper.Map<List<ChildrenDataQueryResult>>(data.Where(e => !e.IsDeleted));
        }
    }
}
