using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecChannelOfServiceCommand
{
    internal class UploadSecChannelOfServiceCommandValidator : AbstractValidator<UploadSecChannelOfServiceCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecChannelOfServiceCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
