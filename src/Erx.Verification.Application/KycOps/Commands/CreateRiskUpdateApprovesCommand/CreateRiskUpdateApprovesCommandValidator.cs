using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CreateRiskUpdateApprovesCommand
{
    internal class CreateRiskUpdateApprovesCommandValidator : AbstractValidator<CreateRiskUpdateApprovesCommand>
    {
        private readonly IValidator<Approve> _approveValidator;

        public CreateRiskUpdateApprovesCommandValidator(IValidator<Approve> approveValidator)
        {
            _approveValidator = approveValidator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateRiskUpdateApprovesCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Approve1).NotEmpty();

            RuleFor(e => e.Approve2).NotEmpty();

            RuleFor(e => e.Id).NotEmpty();

            When(e => e.Approve1 is not null, () =>
            {
                RuleFor(e => e.Approve1).SetValidator(_approveValidator);
            });

            When(e => e.Approve2 is not null, () =>
            {
                RuleFor(e => e.Approve2).SetValidator(_approveValidator);
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
