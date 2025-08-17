using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Mobile.Queries.GetUserAccountQuery
{
    public class GetUserAccountQuery : OktaHttpContextRequest, IRequest<GetUserAccountQueryResult>
    {
    }

    internal class GetUserAccountQueryHandler : IRequestHandler<GetUserAccountQuery, GetUserAccountQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IMapper _mapper;

        public GetUserAccountQueryHandler(IMySqlRepository mySqlRepository, IMapper mapper)
        {
            _mySqlRepository = mySqlRepository;
            _mapper = mapper;
        }

        public async Task<GetUserAccountQueryResult> Handle(GetUserAccountQuery request, CancellationToken cancellationToken)
        {
            var result = await _mySqlRepository.GetAccountInformationAsync(request.OktaId);
            var response = _mapper.Map<GetUserAccountQueryResult>(result);
            return response;
        }
    }
}
