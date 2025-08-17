using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.RejectKycApplicationCommand
{
    internal class RejectKycApplicationCommandValidator : AbstractValidator<RejectKycApplicationCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public RejectKycApplicationCommandValidator(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<RejectKycApplicationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository);

            RuleFor(e => e.Name).NotEmpty();

            RuleFor(e => e.Reason).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
