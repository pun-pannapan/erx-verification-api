using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Mobile.Queries.GetLoyaltyProductQuery
{
    public class GetLoyaltyProductQuery : OktaHttpContextRequest, IRequest<GetLoyaltyProductQueryResult>
    {
    }

    internal class GetLoyaltyProductQueryHandler : IRequestHandler<GetLoyaltyProductQuery, GetLoyaltyProductQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IMapper _mapper;

        public GetLoyaltyProductQueryHandler(IMySqlRepository mySqlRepository, IMapper mapper)
        {
            _mySqlRepository = mySqlRepository;
            _mapper = mapper;
        }

        public async Task<GetLoyaltyProductQueryResult> Handle(GetLoyaltyProductQuery request, CancellationToken cancellationToken)
        {
            var result = await _mySqlRepository.GetLoyaltyTokenInformationAsync();
            var investor = await _mySqlRepository.GetAccountInformationAsync(request.OktaId, false);
            var response = _mapper.Map<GetLoyaltyProductQueryResult>(result);
            response.IsInvestorLoyaltyTokenEnabled = investor.LoyaltyEnabled;
            return response;
        }
    }
}
