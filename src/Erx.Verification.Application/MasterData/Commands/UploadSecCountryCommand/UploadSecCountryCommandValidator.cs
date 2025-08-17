using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecCountryCommand
{
    internal class UploadSecCountryCommandValidator : AbstractValidator<UploadSecCountryCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecCountryCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
