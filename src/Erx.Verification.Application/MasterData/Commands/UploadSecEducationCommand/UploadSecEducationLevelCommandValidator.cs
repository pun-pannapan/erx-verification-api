using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecEducationCommand
{
    internal class UploadSecEducationLevelCommandValidator : AbstractValidator<UploadSecEducationLevelCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecEducationLevelCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
