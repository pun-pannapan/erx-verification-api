using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecUserChannelCommand
{
    internal class UploadSecUserChannelCommandValidator : AbstractValidator<UploadSecUserChannelCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecUserChannelCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
