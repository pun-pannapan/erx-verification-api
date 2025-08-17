using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNdidIdpsMockUpQuery
{
    public class GetNdidIdpsMockUpQuery : KycApplicationRequest, IRequest<GetNdidIdpsMockUpQueryResult>
    {
        public string NodeId { get; set; }
        public string NodeName { get; set; }
        public string AppName { get; set; }
        public bool OnTheFlySupport { get; set; }
        public bool Agent { get; set; }
        public string NodeImage { get; set; }
        public string Information { get; set; }
    }

    internal class GetNdidIdpsMockUpQueryHandler : IRequestHandler<GetNdidIdpsMockUpQuery, GetNdidIdpsMockUpQueryResult>
    {
        private const string EndPoint = "v1/ndidrp/inquire/onboard/idp";
        private const string NameSpace = "citizen_id";
        private readonly IVerificationRepository<Idp> _idpRepository;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IMediator _mediator;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IOptions<NdidRPOptions> _ndidRpOptions;

        public GetNdidIdpsMockUpQueryHandler(IVerificationRepository<Idp> repository,
                IVerificationRepository<KycApplication> kycRepository,
                IDateTimeProvider dateTimeProvider,
                IMediator mediator,
                IJsonSerializer jsonSerializer,
                IOptions<NdidRPOptions> ndidRPOptions)
        {
            _idpRepository = repository;
            _kycRepository = kycRepository;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
            _jsonSerializer = jsonSerializer;
            _ndidRpOptions = ndidRPOptions;
        }

        public async Task<GetNdidIdpsMockUpQueryResult> Handle(GetNdidIdpsMockUpQuery request, CancellationToken cancellationToken)
        {
            //Mockup return like this
            var query = await _idpRepository.QueryDefinitionAsync(c => c.Where(n => n.NodeId != default(string)), cancellationToken);

            Random rnd = new Random();
            int mockResultType = rnd.Next(1, 4);

            var readyToUseList = new List<IdpResponse>();
            var onTheFlySupport = new List<IdpResponse>();
            var noNdid = new List<IdpResponse>();

            switch (mockResultType)
            {
                case 1:
                    readyToUseList = GetIdpResponseList(query, 2);
                    onTheFlySupport = GetIdpResponseList(query, 4);
                    break;
                case 2:
                    onTheFlySupport = GetIdpResponseList(query, 5);
                    break;
                case 3:
                    noNdid = GetIdpResponseList(query, 6);
                    break;
            };

            return new GetNdidIdpsMockUpQueryResult
            {
                ReadyToUseList = readyToUseList,
                OnTheFlySupport = onTheFlySupport,
                NoNdid = noNdid
            };
        }

        private string GetRequestBody(string identifier)
        {
            var requestBody = GetBodyObject(identifier);
            return _jsonSerializer.Serialize<object>(requestBody);
        }

        private NdidRequest GetBodyObject(string identifier)
        {
            var requestTransId = GetTransId();
            return new NdidRequest()
            {
                Header = new NdidHeaderRequest()
                {
                    RequestTranId = requestTransId,
                    RequestDatetime = _dateTimeProvider.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00"),
                    PartnerId = _ndidRpOptions.Value.PartnerId,
                    PartnerSecret = _ndidRpOptions.Value.PartnerSecret,
                },
                PartnerNodeId = _ndidRpOptions.Value.PartnerNodeId,
                NameSpace = NameSpace,
                Identifier = identifier,
                MinIal = _ndidRpOptions.Value.MinIal,
                MinAal = _ndidRpOptions.Value.MinAal,
                OnTheFlySupport = true,
                Mode = _ndidRpOptions.Value.Mode,
                FilterForNodeId = _ndidRpOptions.Value.PartnerNodeId
            };
        }

        private string GetTransId()
        {
            var requestTime = _dateTimeProvider.UtcNow.ToString("yyyyMMddHHmmssfff");
            var randomDigit = GetRandomDigit();
            return string.Format("{0}_{1}", requestTime, randomDigit);
        }

        private string GetRandomDigit()
        {
            var random = new Random();
            var myRandomNumber = random.Next(10000000, 99999999);
            return myRandomNumber.ToString();
        }

        private List<IdpResponse> GetIdpResponseList(IQueryable<Idp> query, int number)
        {
            return query.Select(s => new IdpResponse()
            {
                NodeId = s.NodeId,
                AppName = s.AppName,
                Information = s.Information,
                NodeImage = s.NodeImage,
                NodeName = s.NodeName
            }).Take(number).ToList();
        }
    }
}
