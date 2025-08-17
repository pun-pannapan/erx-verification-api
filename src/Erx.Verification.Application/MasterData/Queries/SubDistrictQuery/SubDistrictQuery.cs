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

namespace Erx.Verification.Application.MasterData.Queries.SubDistrictQuery
{
    public class SubDistrictQuery : IRequest<List<SubDistrictQueryResult>>
    {
        public string Id { get; set; }
        public bool Deleted { get; set; }
        public string ParentId { get; set; }
    }

    internal class SubDistrictQueryHandler : IRequestHandler<SubDistrictQuery, List<SubDistrictQueryResult>>
    {
        private readonly IMasterDataRepository<SubDistrictMasterData> _repository;
        private readonly IMapper _mapper;
        private readonly ICache _cache;

        public SubDistrictQueryHandler(IMasterDataRepository<SubDistrictMasterData> repository, IMapper mapper, ICache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<List<SubDistrictQueryResult>> Handle(SubDistrictQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(SubDistrictQueryHandler)}";
            var data = new List<SubDistrictMasterData>();

            switch (await _cache.KeyExistsAsync(key))
            {
                case true:
                    data = await _cache.GetRecordAsync<List<SubDistrictMasterData>>(key);
                    break;
                case false:
                    data = (await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.SubDistrict),
                        cancellationToken)).ToList();
                    await _cache.SetRecordAsync(key, data, TimeSpan.FromMinutes(30));
                    break;
            };

            return !string.IsNullOrWhiteSpace(request.ParentId)
                ? _mapper.Map<List<SubDistrictQueryResult>>(data.Where(e => !e.IsDeleted && e.ParentIds.Any(f => f == request.ParentId)))
                : !string.IsNullOrWhiteSpace(request.Id)
                    ? _mapper.Map<List<SubDistrictQueryResult>>(data.Where(e => e.Id == request.Id))
                    : _mapper.Map<List<SubDistrictQueryResult>>(request.Deleted
                        ? data
                        : data.Where(e => !e.IsDeleted));
        }
    }
}
