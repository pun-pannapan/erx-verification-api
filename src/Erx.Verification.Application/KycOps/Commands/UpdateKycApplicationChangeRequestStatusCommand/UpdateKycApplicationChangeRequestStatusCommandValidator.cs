using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdateKycApplicationChangeRequestStatusCommand
{
    internal class UpdateKycApplicationChangeRequestStatusCommandValidator : AbstractValidator<UpdateKycApplicationChangeRequestStatusCommand>
    {
        private readonly IVerificationRepository<KycApplicationChangeRequest> _repository;

        public UpdateKycApplicationChangeRequestStatusCommandValidator(IVerificationRepository<KycApplicationChangeRequest> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateKycApplicationChangeRequestStatusCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository);

            RuleFor(e => e.Status)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(ChangeRequestStatus));

            When(e => string.Equals(e.Status, ChangeRequestStatus.Rejected.ToString(),
                    StringComparison.InvariantCultureIgnoreCase),
                () =>
                {
                    RuleFor(e => e.RejectReason).NotEmpty();
                });

            RuleFor(e => e.Name).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
