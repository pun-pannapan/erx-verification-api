using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.CreateNewForeignerRegisterCommand
{
    internal class CreateNewForeignerRegisterCommandValidator : AbstractValidator<CreateNewForeignerRegisterCommand>
    {
        public CreateNewForeignerRegisterCommandValidator()
        {
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateNewForeignerRegisterCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.InvestorGuid)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidInvestorId();

            RuleFor(e => e.InvestorId).NotEmpty();

            RuleFor(e => e.OktaId).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
