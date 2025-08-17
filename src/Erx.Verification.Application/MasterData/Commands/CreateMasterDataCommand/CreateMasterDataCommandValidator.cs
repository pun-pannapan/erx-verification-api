using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.CreateMasterDataCommand
{
    internal class CreateMasterDataCommandValidator : AbstractValidator<CreateMasterDataCommand>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository
            ;
        public CreateMasterDataCommandValidator(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository)
        {
            _repository = repository;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<CreateMasterDataCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(MasterDataType));

            RuleFor(e => e.Id)
                .Cascade(CascadeMode.Stop)
                .Must(e => string.IsNullOrWhiteSpace(e) || Guid.TryParse(e, out _))
                .WithMessage("Invalid Id");

            if (context.InstanceToValidate.ParentIds is not null && context.InstanceToValidate.ParentIds.Any())
            {
                var query = await _repository.QueryDefinitionAsync(e => e.Where(
                        f => context.InstanceToValidate.ParentIds.Contains(f.Id)),
                    cancellation);

                RuleForEach(e => e.ParentIds)
                    .ChildRules(e =>
                    {
                        e.RuleFor(f => f)
                            .Cascade(CascadeMode.Stop)
                            .NotEmpty()
                            .Must(x => query.Any(y => y.Id == x))
                            .WithMessage("Invalid parent ID: [{CollectionIndex}] {PropertyValue}");
                    });
            }

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
