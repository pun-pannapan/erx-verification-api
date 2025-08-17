using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Exchange;
using ERX.Axis.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.EnrollSmsFactorCommand
{
    public class EnrollSmsFactorCommand : OktaHttpContextRequest, IRequest<EnrollSmsFactorCommandResult>
    {
        public string PhoneNumber { get; set; }
    }

    internal class EnrollSmsFactorCommandHandler : IRequestHandler<EnrollSmsFactorCommand, EnrollSmsFactorCommandResult>
    {
        private readonly IOktaService _oktaService;
        private readonly IExchangeRepository<Investor> _investorRepository;

        public EnrollSmsFactorCommandHandler(
            IOktaService oktaService,
            IExchangeRepository<Investor> investorRepository)
        {
            _oktaService = oktaService;
            _investorRepository = investorRepository;
        }

        public async Task<EnrollSmsFactorCommandResult> Handle(EnrollSmsFactorCommand request, CancellationToken cancellationToken)
        {
            var phoneNumber = CleanPhoneNumber(request.PhoneNumber);
            var factorId = await _oktaService.EnrollSmsMfaAsync(request.OktaId, phoneNumber);
            if (!factorId.StartsWith("sms"))
            {
                return new EnrollSmsFactorCommandResult
                {
                    FactorId = factorId
                };
            }

            await _oktaService.AddUserToGroupAsync(request.OktaId, "verified");

            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            investor.MobilePhone = new PhoneNumber
            {
                IsPrimary = true,
                Text = request.PhoneNumber,
                Uri = $"tel:{request.PhoneNumber}"
            };
            await _investorRepository.UpdateEntityAsync(investor);

            return new EnrollSmsFactorCommandResult { FactorId = factorId };
        }

        private static string CleanPhoneNumber(string phoneNumber)
        {
            const string validDigits = "+1234567890";
            return phoneNumber.Aggregate(string.Empty,
                (current, p) => current + (validDigits.Any(e => e == p) ? p.ToString() : string.Empty));
        }
    }
}
