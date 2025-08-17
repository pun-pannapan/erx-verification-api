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

namespace Erx.Verification.Application.Verifications.Commands.ManualVerificationCommand
{
    public class ManualVerificationCommand : AzureAdHttpContextRequest, IRequest<ManualVerificationCommandResult>
    {
        public string InvestorId { get; set; }
        public IFormFile File { get; set; }
        public string Type { get; set; }
        public string Channel { get; set; }
    }

    internal class ManualVerificationCommandHandler : IRequestHandler<ManualVerificationCommand, ManualVerificationCommandResult>
    {
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ICache _cache;

        public ManualVerificationCommandHandler(
            IExchangeRepository<VerificationModel> repository,
            IExchangeRepository<Investor> investorRepository,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider,
            ICache cache
        )
        {
            _repository = repository;
            _investorRepository = investorRepository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
            _cache = cache;
        }

        public async Task<ManualVerificationCommandResult> Handle(ManualVerificationCommand request, CancellationToken cancellationToken)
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
            var fileUrl = await _mediator.Send(new UploadInvestorFileCommand
            {
                InvestorId = request.InvestorId,
                DocType = $"Verification document for {id}",
                File = request.File,
                MetaData = new Dictionary<string, string>
                {
                    {"investorverificationid", id}
                }
            }, cancellationToken);

            var channel = Enum.Parse<VerificationChannel>(request.Channel, true);
            var type = Enum.Parse<VerificationDocumentType>(request.Type, true);
            var model = new VerificationModel
            {
                Id = id,
                Channel = channel,
                CreatedDateTime = _dateTimeProvider.UtcNow,
                InvestorId = request.InvestorId,
                Status = VerificationStatus.Pending,
                Token = Guid.NewGuid().ToString("N"),
                Documents = new List<object>
                {
                    new Document
                    {
                        CreateDateTime = _dateTimeProvider.UtcNow,
                        FileUrl = fileUrl.FileName,
                        Type = type
                    }
                },
                UploadedBy = request.Name,
                UploadedDateTime = _dateTimeProvider.UtcNow
            };

            await _repository.CreateEntityAsync(model);
            await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{request.InvestorId}");

            investor.HighRiskProductVerificationProgress = new StateOfProgress(StateOfProgressType.PendingReview);
            await _investorRepository.UpdateEntityAsync(investor);

            var name = investor.IsCorporate
                ? $"{investor.CorporateNameEn}"
                : $"{investor.NamePrefix} {investor.GivenName} {investor.FamilyName}";
            return new ManualVerificationCommandResult
            {
                Id = model.Id,
                Status = model.Status,
                RejectReason = model.RejectReason,
                Channel = model.Channel,
                CustomerName = name,
                Nationality = investor.Nationality,
                SubmittedDateTime = model.CreatedDateTime,
                VerifiedDateTime = model.LastUpdateDateTime,
                VerifiedBy = model.VerifiedBy,
                UploadedBy = model.UploadedBy,
                UploadedDateTime = model.UploadedDateTime
            };
        }
    }
}
