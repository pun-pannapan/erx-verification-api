using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Investors.Commands.UploadInvestorFileCommand;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using ERX;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Verifications.Commands.CreateNfcVerificationCommand
{
    public class CreateNfcVerificationCommand : OktaHttpContextRequest, IRequest<bool>
    {
        public string Channel { get; set; }
        public string Token { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Nationality { get; set; }
        public string Country { get; set; }
        public string PersonalNumber { get; set; }
        public string Gender { get; set; }
        public string DateOfBirth { get; set; }
        public string PlaceOfBirth { get; set; }
        public string DocumentCode { get; set; }
        public string PassportNumber { get; set; }
        public string IssuingState { get; set; }
        public string DateOfIssue { get; set; }
        public string DateOfExpire { get; set; }
        public string Mrz { get; set; }
        public IFormFile PassportImage { get; set; }
        public IFormFile NfcImage { get; set; }
    }

    internal class CreateNfcVerificationCommandHandler : IRequestHandler<CreateNfcVerificationCommand, bool>
    {
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ICache _cache;
        private readonly IExchangeRepository<Investor> _investorRepository;

        public CreateNfcVerificationCommandHandler(
            IExchangeRepository<VerificationModel> repository,
            IDateTimeProvider dateTimeProvider,
            IMapper mapper,
            IMediator mediator,
            ICache cache,
            IExchangeRepository<Investor> investorRepository)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _mapper = mapper;
            _mediator = mediator;
            _cache = cache;
            _investorRepository = investorRepository;
        }

        public async Task<bool> Handle(CreateNfcVerificationCommand request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            if (investor is null)
            {
                throw new InvestorNotFoundException();
            }

            var verifications = (await _repository.QueryDefinitionAsync(e => e.Where(
                    f => f.InvestorId == request.InvestorId),
                cancellationToken)).ToList();
            if (verifications.Any(e => e.Status == VerificationStatus.Approved))
            {
                throw new VerificationCompletedException();
            }

            if (verifications.Any(e => e.Status is VerificationStatus.Incomplete or VerificationStatus.Pending))
            {
                throw new VerificationIncompleteOrPendingException();
            }

            var id = Guid.NewGuid().ToString("N");
            var imageFileUrl = await _mediator.Send(new UploadInvestorFileCommand
            {
                InvestorId = request.InvestorId,
                DocType = $"Passport image verification for {id}",
                File = request.PassportImage,
                MetaData = new Dictionary<string, string>
                {
                    {"investorverificationid", id}
                }
            }, cancellationToken);

            var nfcPassportFile = await _mediator.Send(new UploadInvestorFileCommand
            {
                InvestorId = request.InvestorId,
                DocType = $"Passport NFC image for {id}",
                File = request.NfcImage,
                MetaData = new Dictionary<string, string>
                {
                    { "investorverificationid", id }
                }
            }, cancellationToken);

            var channel = Enum.Parse<VerificationChannel>(request.Channel, true);
            var nfcPassport = _mapper.Map<Passport>(request);
            nfcPassport.CreateDateTime = _dateTimeProvider.UtcNow;
            nfcPassport.FileUrl = nfcPassportFile.FileName;
            nfcPassport.Type = VerificationDocumentType.PassportNfc;
            var model = new VerificationModel
            {
                Id = id,
                Channel = channel,
                CreatedDateTime = _dateTimeProvider.UtcNow,
                InvestorId = request.InvestorId,
                Status = investor.Nationality == "Thailand" ? VerificationStatus.Pending : VerificationStatus.Incomplete,
                Token = Guid.NewGuid().ToString("N"),
                Documents = new List<object>
                {
                    new Document
                    {
                        CreateDateTime = _dateTimeProvider.UtcNow,
                        FileUrl = imageFileUrl.FileName,
                        Type = VerificationDocumentType.PassportImage
                    },
                    nfcPassport
                }
            };

            await _repository.CreateEntityAsync(model);
            await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{request.InvestorId}");

            investor.HighRiskProductVerificationProgress = investor.Nationality == "Thailand"
                ? new StateOfProgress(StateOfProgressType.PendingReview)
                : new StateOfProgress(StateOfProgressType.InProgressWaitingForUser);
            await _investorRepository.UpdateEntityAsync(investor);

            return true;
        }
    }
}
