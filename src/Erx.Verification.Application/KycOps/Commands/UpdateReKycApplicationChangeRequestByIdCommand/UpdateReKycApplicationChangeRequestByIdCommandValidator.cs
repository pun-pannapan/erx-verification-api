using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdateReKycApplicationChangeRequestByIdCommand
{
    internal class UpdateReKycApplicationChangeRequestByIdCommandValidator : AbstractValidator<UpdateReKycApplicationChangeRequestByIdCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateReKycApplicationChangeRequestByIdCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.DateOfExpiry)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            When(e => !string.IsNullOrWhiteSpace(e.ThailandIdCardNumber), () =>
            {
                RuleFor(e => e.ThailandIdCardNumber).ThaiIdCardNumber();

                RuleFor(e => e.LaserId).NotEmpty();

                RuleFor(e => e.PassportNumber).Must(string.IsNullOrWhiteSpace);
            });

            When(e => !string.IsNullOrWhiteSpace(e.PassportNumber), () =>
            {
                RuleFor(e => e.ThailandIdCardNumber).Must(string.IsNullOrWhiteSpace);

                RuleFor(e => e.LaserId).Must(string.IsNullOrWhiteSpace);
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
