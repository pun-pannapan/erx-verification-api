using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdatePassportCommand
{
    public class UpdatePassportCommand : UpdateKycApplicationRequest, IRequest<UpdatePassportCommandResult>
    {
        public string PassportNumber { get; set; }
        public string DateOfExpiry { get; set; }
        public string TitleId { get; set; }
        public string TitleDescription { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string ThaiTaxId { get; set; }
        public string DateOfBirth { get; set; }
    }

    internal class UpdatePassportCommandHandler : IRequestHandler<UpdatePassportCommand, UpdatePassportCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdatePassportCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<TitleMasterData> titleRepository,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _titleRepository = titleRepository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdatePassportCommandResult> Handle(UpdatePassportCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            var matiReference = application.MatiVerification?.References?.FirstOrDefault(e => e.IsActive);
            var title = await _titleRepository.GetEntityWithDescriptionAsync(
                request.TitleId,
                MasterDataType.Title,
                request.TitleDescription);
            application.Passport ??= new Passport();

            application.Passport.PassportNumber = request.PassportNumber;
            application.Passport.FirstName = request.FirstName;
            application.Passport.LastName = request.LastName;
            application.Passport.ThaiTaxId = request.ThaiTaxId;
            application.Passport.MiddleName = request.MiddleName;
            application.Passport.ExpiryDate = _dateTimeProvider.Parse(request.DateOfExpiry);
            application.Passport.DateOfBirth = _dateTimeProvider.Parse(request.DateOfBirth);
            application.Passport.Title = title;

            application.FirstNameEnglish = request.FirstName;
            application.MiddleNameEnglish = request.MiddleName;
            application.LastNameEnglish = request.LastName;
            application.Title = title;
            application.DateOfBirth = _dateTimeProvider.Parse(request.DateOfBirth);
            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            return new UpdatePassportCommandResult();
        }
    }
}
