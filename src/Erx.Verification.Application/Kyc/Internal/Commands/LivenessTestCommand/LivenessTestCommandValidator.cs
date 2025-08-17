using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.LivenessTestCommand
{
    internal class LivenessTestCommandValidator : AbstractValidator<LivenessTestCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public LivenessTestCommandValidator(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<LivenessTestCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.InvestorGuid)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidInvestorId();

            RuleFor(e => e.InvestorId).NotEmpty();

            RuleFor(e => e.OktaId).NotEmpty();

            RuleFor(e => e.ApplicationId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository);

            RuleFor(e => e.File)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
