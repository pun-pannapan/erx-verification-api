using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateFamilyInformationCommand
{
    internal class UpdateFamilyInformationCommandValidator : AbstractValidator<UpdateFamilyInformationCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;
        private readonly IValidator<IOccupation> _occupationValidator;
        private readonly IValidator<IPepRelationship> _relationshipValidator;

        public UpdateFamilyInformationCommandValidator(
            IValidator<UpdateKycApplicationRequest> validator,
            IValidator<IOccupation> occupationValidator,
            IValidator<IPepRelationship> relationshipValidator)
        {
            _validator = validator;
            _occupationValidator = occupationValidator;
            _relationshipValidator = relationshipValidator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateFamilyInformationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.IsUltimateBeneficialOwner).Must(e => e);

            When(e => e.IsRisk3Occupation, () =>
            {
                RuleFor(e => e).SetValidator(_occupationValidator);
            });

            When(e => e.IsPep, () =>
            {
                RuleFor(e => e).SetValidator(_relationshipValidator);
            });

            When(e => e.IsAml, () =>
            {
                RuleFor(e => e.AmlDescription).NotEmpty();

                RuleFor(e => e.AmlYear).NotEmpty();
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
