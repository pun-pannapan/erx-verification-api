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

namespace Erx.Verification.Application.Verifications.Commands.OtherVerificationDocumentCommand
{
    public class OtherVerificationDocumentCommand : OktaHttpContextRequest, IRequest<bool>
    {
        public string Token { get; set; }
        public IFormFile File { get; set; }
        public string Type { get; set; }
    }

    internal class OtherVerificationDocumentCommandHandler : IRequestHandler<OtherVerificationDocumentCommand, bool>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly ICache _cache;

        public OtherVerificationDocumentCommandHandler(
            IExchangeRepository<VerificationModel> repository,
            IMediator mediator,
            ICache cache,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> investorRepository)
        {
            _repository = repository;
            _mediator = mediator;
            _cache = cache;
            _dateTimeProvider = dateTimeProvider;
            _investorRepository = investorRepository;
        }

        public async Task<bool> Handle(OtherVerificationDocumentCommand request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            if (investor is null || string.Equals(investor.Nationality, "Thailand", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new InvestorNotFoundException();
            }

            var documents = (await _repository.QueryDefinitionAsync(e => e.Where(
                        f => f.InvestorId == request.InvestorId &&
                             f.Token == request.Token &&
                             f.Status == VerificationStatus.Incomplete &&
                             f.Channel == VerificationChannel.NfcPassport),
                    cancellationToken))
                .ToList();
            var verification = documents.FirstOrDefault();
            if (verification is null)
            {
                throw new VerificationNotFoundException();
            }

            var imageFileUrl = await _mediator.Send(new UploadInvestorFileCommand
            {
                InvestorId = request.InvestorId,
                DocType = $"Verification document for {verification.Id}",
                File = request.File,
                MetaData = new Dictionary<string, string>
                {
                    {"investorverificationid", verification.Id}
                }
            }, cancellationToken);

            verification.Status = VerificationStatus.Pending;
            verification.Token = Guid.NewGuid().ToString("N");
            verification.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            verification.Documents.Add(new Document
            {
                CreateDateTime = _dateTimeProvider.UtcNow,
                FileUrl = imageFileUrl.FileName,
                Type = (VerificationDocumentType)Enum.Parse(typeof(VerificationDocumentType), request.Type, true)
            });

            await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{request.InvestorId}");
            await _repository.UpdateEntityAsync(verification);

            investor.HighRiskProductVerificationProgress = new StateOfProgress(StateOfProgressType.PendingReview);
            await _investorRepository.UpdateEntityAsync(investor);

            return true;
        }
    }
}
