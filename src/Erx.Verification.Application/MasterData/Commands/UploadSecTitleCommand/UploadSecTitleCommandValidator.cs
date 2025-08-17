using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecTitleCommand
{
    internal class UploadSecTitleCommandValidator : AbstractValidator<UploadSecTitleCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecTitleCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
