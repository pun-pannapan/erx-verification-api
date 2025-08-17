using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecWalletFlagCommand
{
    internal class UploadSecWalletFlagCommandValidator : AbstractValidator<UploadSecWalletFlagCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecWalletFlagCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
