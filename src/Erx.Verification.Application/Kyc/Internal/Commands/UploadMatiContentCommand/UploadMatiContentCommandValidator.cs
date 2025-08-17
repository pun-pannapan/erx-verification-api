using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UploadMatiContentCommand
{
    internal class UploadMatiContentCommandValidator : AbstractValidator<UploadMatiContentCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public UploadMatiContentCommandValidator(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadMatiContentCommand> context, CancellationToken cancellation = new CancellationToken())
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

            RuleFor(e => e.Stream)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => e.Length > 0);

            RuleFor(e => e.FileName).NotEmpty();

            RuleFor(e => e.ContentType).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
