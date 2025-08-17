using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdateReKycDuplicateCommand
{
    internal class UpdateInvestorCommandValidator : AbstractValidator<UpdateInvestorCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateInvestorCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(x => x.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
