using Erx.Verification.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Pii.Queries.GetInvestorPiiQuery
{
    internal class GetInvestorPiiQueryValidator : AbstractValidator<GetInvestorPiiQuery>
    {
        private readonly IEncryptionService _encryptionService;

        public GetInvestorPiiQueryValidator(IEncryptionService encryptionService)
        {
            _encryptionService = encryptionService;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<GetInvestorPiiQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            var passphrase = await _encryptionService.GetPassphraseAsync(context.InstanceToValidate.Token);
            RuleFor(e => e.Token).NotEmpty();
            RuleFor(e => e.Ids)
                .NotEmpty()
                .WithName("IDs")
                .Must(e => !string.IsNullOrWhiteSpace(passphrase))
                .WithMessage("Invalid passphrase");
            When(e => !string.IsNullOrWhiteSpace(passphrase) && e.Ids.Any(), () =>
            {
                RuleForEach(e => e.Ids)
                    .NotEmpty()
                    .WithMessage("ID: {CollectionIndex} is empty.")
                    .Must(e =>
                    {
                        try
                        {
                            _encryptionService.Decrypt(passphrase, e);
                            return true;
                        }
                        catch
                        {
                            return false;
                        }
                    })
                    .WithMessage("ID: {CollectionIndex} '{PropertyValue}' is malformed.");
            });
            return await base.ValidateAsync(context, cancellation);
        }
    }
}
