using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdatePassportDuplicateCommand
{
    internal class UpdatePassportDuplicateCommandValidator : AbstractValidator<UpdatePassportDuplicateCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdatePassportDuplicateCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(x => x.ApplicationId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();
            return base.ValidateAsync(context, cancellation);
        }
    }
}
