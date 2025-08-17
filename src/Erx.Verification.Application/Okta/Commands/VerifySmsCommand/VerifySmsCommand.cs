using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Exchange;
using ERX.Axis.Data;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.VerifySmsCommand
{
    public class VerifySmsCommand : OktaHttpContextRequest, IRequest<VerifySmsCommandResult>
    {
        public string FactorId { get; set; }
        public string Token { get; set; }
    }

    internal class VerifySmsCommandHandler : IRequestHandler<VerifySmsCommand, VerifySmsCommandResult>
    {
        private readonly IOktaService _oktaService;
        private readonly IExchangeRepository<Investor> _investorRepository;

        public VerifySmsCommandHandler(IOktaService oktaService, IExchangeRepository<Investor> investorRepository)
        {
            _oktaService = oktaService;
            _investorRepository = investorRepository;
        }

        public async Task<VerifySmsCommandResult> Handle(VerifySmsCommand request, CancellationToken cancellationToken)
        {
            var (isSuccess, phoneNumber) = await _oktaService.VerifySmsAsync(request.OktaId, request.FactorId, request.Token);
            if (!isSuccess || string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new GenericException("Invalid MFA token");
            }

            await _oktaService.AddUserToGroupAsync(request.OktaId, "verified");

            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            investor.MobilePhone = new PhoneNumber
            {
                IsPrimary = true,
                Text = phoneNumber,
                Uri = $"tel:{phoneNumber}"
            };
            await _investorRepository.UpdateEntityAsync(investor);

            return new VerifySmsCommandResult();
        }
    }
}
