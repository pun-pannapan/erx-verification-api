using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.PassportValidate.Commands.PassportValidateCommand
{
    internal class PassportValidateCommandValidator : AbstractValidator<PassportValidateCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<PassportValidateCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
