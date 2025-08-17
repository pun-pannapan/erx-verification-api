using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Application.Verifications.Queries.GetVerificationDocumentsQuery;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Azure.Cosmos.Serialization.HybridRow;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNfcPassprotQuery
{
    public class GetNfcPassportQuery : OktaHttpContextRequest, IRequest<GetNfcPassportQueryResult>
    {
        public string ApplicationId { get; set; }
    }

    internal class GetNfcPassportQueryHandler : IRequestHandler<GetNfcPassportQuery, GetNfcPassportQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IBlobService _blobService;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<VerificationModel> _investorVerificationRepository;

        public GetNfcPassportQueryHandler(
             IVerificationRepository<KycApplication> repository,
             IJsonSerializer jsonSerializer,
            IBlobService blobService,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<VerificationModel> investorVerificationRepository
        )
        {
            _repository = repository;
            _jsonSerializer = jsonSerializer;
            _blobService = blobService;
            _investorRepository = investorRepository;
            _investorVerificationRepository = investorVerificationRepository;
        }

        public async Task<GetNfcPassportQueryResult> Handle(GetNfcPassportQuery request, CancellationToken cancellationToken)
        {
            var kycApplication = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            if (kycApplication == null) return default;

            var result = new GetNfcPassportQueryResult()
            {
                Documents = new List<PassportDocument>()
            };

            if (kycApplication.NewForeignerRegister != null)
            {
                // Load NFC Passport From kyc > NewForeignerRegister for Non-Thai Register
                foreach (var item in kycApplication.NewForeignerRegister.Documents)
                {
                    var doc = GetNfcPassport(item);
                    if (doc != null) result.Documents.Add(doc);
                }

                if (result.Documents.Any())
                {
                    result.Status = kycApplication.NewForeignerRegister.Status;
                    return result;
                }
            }
            else
            {
                // Load NFC Passport from investor verification for Thai Upgrade
                var investor = (await _investorRepository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == kycApplication.OktaId))).FirstOrDefault();
                if (investor == null) return default;

                var investorVerification = (await _investorVerificationRepository.QueryDefinitionAsync(k => k.Where(c => c.InvestorId == investor.Id))).OrderByDescending(v => v.LastUpdateDateTime).FirstOrDefault();
                if (investorVerification == null) return default;

                foreach (var item in investorVerification.Documents)
                {
                    var doc = GetNfcPassport(item);
                    if (doc != null) result.Documents.Add(doc);
                }

                if(result.Documents.Any())
                {
                    result.Status = Domain.Enums.NfcReaderStatus.Completed;
                    return result;
                }
            }

            return default;
        }

        private PassportDocument GetNfcPassport(object doc)
        {
            Document document = _jsonSerializer.Deserialize<Document>(doc.ToString());
            if (document.Type == Domain.Enums.VerificationDocumentType.PassportNfc || document.Type == Domain.Enums.VerificationDocumentType.PassportImage)
            {
                return new PassportDocument()
                {
                    Document = _jsonSerializer.Deserialize<object>(doc.ToString()),
                    ImageUrl = _blobService.GetDocumentUri(document.FileUrl).AbsoluteUri
                };
            }

            return null;
        }
    }
}
