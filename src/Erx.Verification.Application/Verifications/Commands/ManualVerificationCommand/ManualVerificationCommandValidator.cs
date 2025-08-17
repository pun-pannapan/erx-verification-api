using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Verifications.Commands.ManualVerificationCommand
{
    internal class ManualVerificationCommandValidator : AbstractValidator<ManualVerificationCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<ManualVerificationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(VerificationDocumentType));

            RuleFor(e => e.Channel)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(VerificationChannel));

            RuleFor(e => e.File).NotNull();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
