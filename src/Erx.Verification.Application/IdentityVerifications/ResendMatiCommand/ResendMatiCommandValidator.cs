using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.ResendMatiCommand
{
    internal class ResendMatiCommandValidator : AbstractValidator<ResendMatiCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public ResendMatiCommandValidator(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<ResendMatiCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.ApplicationId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository)
                .MustValidMatiInformation(_repository);

            return base.ValidateAsync(context, cancellation);
        }
    }
}
