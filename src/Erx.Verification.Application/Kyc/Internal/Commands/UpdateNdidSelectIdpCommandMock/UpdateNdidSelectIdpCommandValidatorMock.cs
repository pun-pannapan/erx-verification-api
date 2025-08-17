using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidSelectIdpCommandMock
{
    internal class UpdateNdidSelectIdpCommandValidatorMock : AbstractValidator<UpdateNdidSelectIdpCommandMock>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateNdidSelectIdpCommandMock> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.NodeId)
                .NotNull()
                .NotEmpty()
                .WithMessage("NodeId not found");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
