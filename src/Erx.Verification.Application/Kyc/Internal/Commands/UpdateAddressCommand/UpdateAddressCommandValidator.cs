using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateAddressCommand
{
    internal class UpdateAddressCommandValidator : AbstractValidator<UpdateAddressCommand>
    {
        private readonly IValidator<IAddress> _addressValidator;
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateAddressCommandValidator(
            IValidator<IAddress> addressValidator,
            IValidator<UpdateKycApplicationRequest> validator)
        {
            _addressValidator = addressValidator;
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateAddressCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.HouseRegisteredAddress).NotEmpty();
            When(e => e?.HouseRegisteredAddress is not null, () =>
            {
                RuleFor(e => e.HouseRegisteredAddress).SetValidator(_addressValidator);
            });

            RuleFor(e => e.CurrentAddress).NotEmpty();
            When(e => e?.CurrentAddress is not null, () =>
            {
                RuleFor(e => e.CurrentAddress).SetValidator(_addressValidator);
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
