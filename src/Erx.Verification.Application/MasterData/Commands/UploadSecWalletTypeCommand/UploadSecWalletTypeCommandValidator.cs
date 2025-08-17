using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecWalletTypeCommand
{
    internal class UploadSecWalletTypeCommandValidator : AbstractValidator<UploadSecWalletTypeCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecWalletTypeCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
