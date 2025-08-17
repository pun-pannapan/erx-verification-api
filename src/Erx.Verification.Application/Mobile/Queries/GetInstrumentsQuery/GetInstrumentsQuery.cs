using AutoMapper;
using Erx.Verification.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Mobile.Queries.GetInstrumentsQuery
{
    public class GetInstrumentsQuery : IRequest<List<GetInstrumentsQueryResult>>
    {
    }

    internal class GetInstrumentsQueryHandler : IRequestHandler<GetInstrumentsQuery, List<GetInstrumentsQueryResult>>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IApexService _apexService;
        private readonly IMapper _mapper;

        public GetInstrumentsQueryHandler(IMySqlRepository mySqlRepository, IApexService apexService, IMapper mapper)
        {
            _mySqlRepository = mySqlRepository;
            _apexService = apexService;
            _mapper = mapper;
        }

        public async Task<List<GetInstrumentsQueryResult>> Handle(GetInstrumentsQuery request, CancellationToken cancellationToken)
        {
            var results = new List<GetInstrumentsQueryResult>();
            var instruments = await _mySqlRepository.GetInstrumentsAsync();
            foreach (var instrument in instruments.Select(instrument => _mapper.Map<GetInstrumentsQueryResult>(instrument)))
            {
                var level1 = await _apexService.GetLevel1Async(instrument.Id);
                instrument.Level1 = _mapper.Map<Level1>(level1);
                results.Add(instrument);
            }

            return results;
        }
    }
}
