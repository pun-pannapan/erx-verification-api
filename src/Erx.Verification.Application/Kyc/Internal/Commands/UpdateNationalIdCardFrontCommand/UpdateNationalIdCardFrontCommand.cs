using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalIdCardFrontCommand
{
    public class UpdateNationalIdCardFrontCommand : UpdateKycApplicationRequest, IRequest<UpdateNationalIdCardFrontCommandResult>
    {
        public string IdCardNumber { get; set; }
        public string FirstNameEnglish { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string LastNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameThai { get; set; }
        public string TitleId { get; set; }
        public string TitleDescription { get; set; }
        public string DateOfBirth { get; set; }
        public string DateOfExpiry { get; set; }
    }

    internal class UpdateNationalIdCardFrontCommandHandler : IRequestHandler<UpdateNationalIdCardFrontCommand, UpdateNationalIdCardFrontCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateNationalIdCardFrontCommandHandler(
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

        public async Task<UpdateNationalIdCardFrontCommandResult> Handle(UpdateNationalIdCardFrontCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            var title = await _titleRepository.GetEntityWithDescriptionAsync(
                request.TitleId,
                MasterDataType.Title,
                request.TitleDescription);
            application.NationalIdCard ??= new NationalIdCard();
            application.NationalIdCard.IdCardNumber = request.IdCardNumber;
            application.NationalIdCard.ExpiryDate = _dateTimeProvider.Parse(request.DateOfExpiry);
            application.NationalIdCard.Title = title;
            application.NationalIdCard.FirstNameThai = request.FirstNameThai;
            application.NationalIdCard.MiddleNameThai = request.MiddleNameThai;
            application.NationalIdCard.LastNameThai = request.LastNameThai;
            application.NationalIdCard.FirstNameEnglish = request.FirstNameEnglish;
            application.NationalIdCard.MiddleNameEnglish = request.MiddleNameEnglish;
            application.NationalIdCard.LastNameEnglish = request.LastNameEnglish;
            application.NationalIdCard.DateOfBirth = _dateTimeProvider.Parse(request.DateOfBirth);

            application.FirstNameThai = request.FirstNameThai;
            application.MiddleNameThai = request.MiddleNameThai;
            application.LastNameThai = request.LastNameThai;

            application.FirstNameEnglish = request.FirstNameEnglish;
            application.MiddleNameEnglish = request.MiddleNameEnglish;
            application.LastNameEnglish = request.LastNameEnglish;

            application.Title = title;
            if (title is not null && title.English.ToLowerInvariant() == "other")
            {
                application.Title.Description = request.TitleDescription;
            }

            application.DateOfBirth = _dateTimeProvider.Parse(request.DateOfBirth);
            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            return new UpdateNationalIdCardFrontCommandResult();
        }
    }
}
