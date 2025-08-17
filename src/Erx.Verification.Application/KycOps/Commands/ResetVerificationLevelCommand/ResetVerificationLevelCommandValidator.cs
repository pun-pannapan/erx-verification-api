using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.ResetVerificationLevelCommand
{
    internal class ResetVerificationLevelCommandValidator : AbstractValidator<ResetVerificationLevelCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<ResetVerificationLevelCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            When(x => x.DateTime is not null, () =>
            {
                RuleFor(e => e.DateTime)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .DateTimeFormat("yyyy-MM-dd")
                    .WithMessage("Date format is invalid.");
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
