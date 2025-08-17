using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetStateValueQuery
{
    internal class GetStateValueQueryValidator : AbstractValidator<GetStateValueQuery>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetStateValueQueryValidator(IVerificationRepository<KycApplication> repository,
                                            IValidator<KycApplicationRequest> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<GetStateValueQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            var kycApplication = await _repository.QueryDefinitionAsync(c =>
                c.Where(k => k.OktaId == context.InstanceToValidate.OktaId)
                 .OrderByDescending(k => k.LastUpdateDateTime));  // Ordering by the last updated timestamp

            var application = kycApplication.FirstOrDefault();

            //if (application == null)
            //{
            //    Log.Information("No application found for OktaId {OktaId}", context.InstanceToValidate.OktaId);                
            //}
            //else if (application.Id != context.InstanceToValidate.ApplicationId)
            //{
            //    Log.Information("ApplicationId mismatch. Expected {ExpectedApplicationId}, found {FoundApplicationId}", context.InstanceToValidate.ApplicationId, application.Id);               
            //}

            //if (application == null || application.Id != context.InstanceToValidate.ApplicationId)
            //{
            //    context.AddFailure("Unauthorized to check the specific information");
            //}

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
