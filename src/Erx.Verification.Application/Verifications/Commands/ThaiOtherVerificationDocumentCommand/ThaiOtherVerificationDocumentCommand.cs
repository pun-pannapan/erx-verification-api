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

namespace Erx.Verification.Application.Verifications.Commands.ThaiOtherVerificationDocumentCommand
{
    public class ThaiOtherVerificationDocumentCommand : OktaHttpContextRequest, IRequest<bool>
    {
        public string Token { get; set; }
        public IFormFile File { get; set; }
        public string Channel { get; set; }
        public string Type { get; set; }
    }

    internal class ThaiOtherVerificationDocumentCommandHandler : IRequestHandler<ThaiOtherVerificationDocumentCommand, bool>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly ICache _cache;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public ThaiOtherVerificationDocumentCommandHandler(
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<VerificationModel> repository,
            ICache cache,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider)
        {
            _investorRepository = investorRepository;
            _repository = repository;
            _cache = cache;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<bool> Handle(ThaiOtherVerificationDocumentCommand request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            if (investor is null || !string.Equals(investor.Nationality, "Thailand", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new InvestorNotFoundException();
            }

            var docs = (await _repository.QueryDefinitionAsync(e => e.Where(
                    f => f.InvestorId == request.InvestorId), cancellationToken))
                .ToList();

            if (docs.Any(e => e.Status == VerificationStatus.Approved))
            {
                throw new VerificationCompletedException();
            }

            if (docs.Any(e => e.Status is VerificationStatus.Incomplete or VerificationStatus.Pending))
            {
                throw new VerificationIncompleteOrPendingException();
            }

            var id = Guid.NewGuid().ToString("N");
            var imageFileUrl = await _mediator.Send(new UploadInvestorFileCommand
            {
                InvestorId = request.InvestorId,
                DocType = $"Verification document for {id}",
                File = request.File,
                MetaData = new Dictionary<string, string>
                {
                    {"investorverificationid", id}
                }
            }, cancellationToken);

            var model = new VerificationModel
            {
                Id = id,
                Channel = Enum.Parse<VerificationChannel>(request.Channel, true),
                CreatedDateTime = _dateTimeProvider.UtcNow,
                InvestorId = request.InvestorId,
                Status = VerificationStatus.Pending,
                Token = Guid.NewGuid().ToString("N"),
                Documents = new List<object>
                {
                    new Document
                    {
                        CreateDateTime = _dateTimeProvider.UtcNow,
                        FileUrl = imageFileUrl.FileName,
                        Type = Enum.Parse<VerificationDocumentType>(request.Type, true)
                    }
                }
            };

            await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{request.InvestorId}");
            await _repository.CreateEntityAsync(model);

            investor.HighRiskProductVerificationProgress = new StateOfProgress(StateOfProgressType.PendingReview);
            await _investorRepository.UpdateEntityAsync(investor);

            return true;
        }
    }
}
