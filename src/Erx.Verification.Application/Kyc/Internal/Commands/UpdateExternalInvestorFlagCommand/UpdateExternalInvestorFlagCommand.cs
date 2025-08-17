using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateExternalInvestorFlagCommand
{
    public class UpdateExternalInvestorFlagCommand : IRequest<UpdateExternalInvestorFlagCommandResult>
    {
        public string InvestorId { get; set; }
    }

    internal class UpdateExternalInvestorFlagCommandHandler : IRequestHandler<UpdateExternalInvestorFlagCommand, UpdateExternalInvestorFlagCommandResult>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;

        public UpdateExternalInvestorFlagCommandHandler(IExchangeRepository<Investor> investorRepository)
        {
            _investorRepository = investorRepository;
        }

        public async Task<UpdateExternalInvestorFlagCommandResult> Handle(UpdateExternalInvestorFlagCommand request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);

            if (investor is null) return new UpdateExternalInvestorFlagCommandResult();

            investor.IsSedInvestor = true;
            await _investorRepository.UpdateEntityAsync(investor);

            return new UpdateExternalInvestorFlagCommandResult();
        }
    }
}
