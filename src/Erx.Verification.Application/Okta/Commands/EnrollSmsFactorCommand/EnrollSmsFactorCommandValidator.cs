using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Domain.Models.Exchange;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Options;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.EnrollSmsFactorCommand
{
    internal class EnrollSmsFactorCommandValidator : AbstractValidator<EnrollSmsFactorCommand>
    {
        private readonly OktaOptions _options;
        private readonly IExchangeRepository<Investor> _repository;
        private readonly IOktaService _oktaService;

        public EnrollSmsFactorCommandValidator(IOptions<OktaOptions> options, IExchangeRepository<Investor> repository, IOktaService oktaService)
        {
            _repository = repository;
            _oktaService = oktaService;
            _options = options.Value;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<EnrollSmsFactorCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.InvestorId).NotEmpty();

            RuleFor(e => e.OktaId)
                .NotEmpty()
                .MustAsync(async (e, oktaId, cancellationToken) =>
                {
                    var isUserVerified = await _oktaService.IsUserVerifiedAsync(oktaId);
                    return !isUserVerified;
                })
                .WithMessage("Phone number is already verified, please contact support team.");

            RuleFor(e => e.PhoneNumber).NotEmpty();

            When(e => !string.IsNullOrWhiteSpace(e.PhoneNumber) && _options.IsPhoneDuplicateCheck, () =>
            {
                RuleFor(e => e.PhoneNumber)
                    .MustNotDuplicatePhoneNumber(context.InstanceToValidate.InvestorId, _repository);
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
