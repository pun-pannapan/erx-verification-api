using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.UpdateLedStatusCommand
{
    internal class UpdateLedStatusCommandValidator : AbstractValidator<UpdateLedStatusCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public UpdateLedStatusCommandValidator(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateLedStatusCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.ApplicationId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository);

            return base.ValidateAsync(context, cancellation);
        }
    }
}
