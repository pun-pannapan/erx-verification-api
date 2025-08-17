using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.UpdateComplyAdvantageCommand
{
    internal class UpdateComplyAdvantageCommandValidator : AbstractValidator<UpdateComplyAdvantageCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public UpdateComplyAdvantageCommandValidator(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateComplyAdvantageCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.ApplicationId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository);

            return base.ValidateAsync(context, cancellation);
        }
    }
}
