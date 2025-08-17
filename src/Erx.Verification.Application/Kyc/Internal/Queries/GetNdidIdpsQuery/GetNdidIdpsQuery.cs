using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNdidIdpsQuery
{
    public class GetNdidIdpsQuery : KycApplicationRequest, IRequest<GetNdidIdpsQueryResult>
    {
        public string NodeId { get; set; }
        public string NodeName { get; set; }
        public string AppName { get; set; }
        public bool OnTheFlySupport { get; set; }
        public bool Agent { get; set; }
        public string NodeImage { get; set; }
        public string Information { get; set; }
    }

    public class IdpInternalResponse
    {
        public string NodeId { get; set; }
        public string NodeName { get; set; }
        public string AppName { get; set; }
        public string NodeImage { get; set; }
        public SupportInformation Information { get; set; }
        public string IndustryCode { get; set; }
        public string CompanyCode { get; set; }
    }

    internal class GetNdidIdpsQueryHandler : IRequestHandler<GetNdidIdpsQuery, GetNdidIdpsQueryResult>
    {
        private const string EndPointOnboard = "v1/ndidrp/inquire/onboard/idp";
        private const string EndPointInquire = "v1/ndidrp/inquire/idp";
        private const string EndPointAs = "v1/ndidrp/inquire/as";
        private const string NameSpace = "citizen_id";
        private const string ServiceId = "001.cust_info_001";
        private readonly IVerificationRepository<Idp> _idpRepository;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IMediator _mediator;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IOptions<NdidRPOptions> _ndidRpOptions;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly ILogger _logger;

        public GetNdidIdpsQueryHandler(IVerificationRepository<Idp> repository,
                IVerificationRepository<KycApplication> kycRepository,
                IDateTimeProvider dateTimeProvider,
                IMediator mediator,
                IJsonSerializer jsonSerializer,
                IOptions<NdidRPOptions> ndidRPOptions,
                IExchangeRepository<InvestorV2> investorV2Repository,
                ILogger logger)
        {
            _idpRepository = repository;
            _kycRepository = kycRepository;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
            _jsonSerializer = jsonSerializer;
            _ndidRpOptions = ndidRPOptions;
            _investorV2Repository = investorV2Repository;
            _logger = logger;
        }

        public async Task<GetNdidIdpsQueryResult> Handle(GetNdidIdpsQuery request, CancellationToken cancellationToken)
        {
            var application = await _kycRepository.GetEntityByIdAsync(request.ApplicationId);
            if (application == null)
                throw new NullReferenceException("Application Not Found");

            var identifier = application.NationalIdCard?.OcrFront?.IdNumber?.Replace(" ", "")
                              ?? application.NationalIdCard?.IdCardNumber?.Replace(" ", "")
                              ?? default(string);

            if (string.IsNullOrEmpty(identifier))
                throw new NullReferenceException("Identifier Not Found");

            // Set body
            var bodyOnboard = GetRequestOnboardBody(identifier);
            var bodyInquire = GetRequestInquireBody(identifier);
            var bodyAs = GetRequestAsBody(identifier);

            // Call Api
            var resultOnboardObject = await CallInquireOnboardIdp(bodyOnboard, cancellationToken);
            var resultInquireObject = await CallInquireIdp(bodyInquire, cancellationToken);
            // var resultAsObject = await CallInquireAs(bodyAs, cancellationToken);

            var readyToUseList = new List<IdpInternalResponse>();
            var nonNdidList = new List<IdpInternalResponse>();
            var onTheFlySupport = new List<IdpInternalResponse>();
            var asIdList = new List<string>();

            var onboardNodeIds = new HashSet<string>();

            // Process Onboard IDP list
            if (resultOnboardObject.Header != null && resultOnboardObject.DataRequestLists != null)
            {
                _logger.Information($"process set readyToUseList from onboard/idp");
                _logger.Information($"count DataRequestLists : {resultOnboardObject.DataRequestLists.Count}");
                foreach (var dataList in resultOnboardObject.DataRequestLists)
                {
                    var ndidNodeName = _jsonSerializer.Deserialize<NdidNodeName>(dataList.NodeName);

                    var item = new IdpInternalResponse()
                    {
                        NodeId = dataList.NodeId,
                        NodeName = ndidNodeName.MarketingNameEn,
                        IndustryCode = ndidNodeName.IndustryCode,
                        CompanyCode = ndidNodeName.CompanyCode
                    };

                    var idp = (await _idpRepository.QueryDefinitionAsync(i => i.Where(c => c.NodeId == dataList.NodeId))).FirstOrDefault();
                    if (idp != null)
                    {
                        item.AppName = idp.AppName;
                        item.NodeImage = idp.NodeImage;
                        item.Information = idp.Information;
                    }
                    else
                    {
                        // Handle the case where no IDP is found
                        _logger.Warning("No IDP found for NodeId: {NodeId}", dataList.NodeId);
                    }

                    onboardNodeIds.Add(dataList.NodeId);
                    readyToUseList.Add(item);
                }
                _logger.Information($"finished process set readyToUseList from onboard/idp");
            }

            // Process Inquiry IDP list
            if (resultInquireObject.Header != null && resultInquireObject.DataRequestLists != null)
            {
                _logger.Information($"process set readyToUseList from inquire/idp");
                _logger.Information($"count DataRequestLists : {resultInquireObject.DataRequestLists.Count}");
                foreach (var dataList in resultInquireObject.DataRequestLists)
                {
                    var ndidNodeName = _jsonSerializer.Deserialize<NdidNodeName>(dataList.NodeName);

                    var item = new IdpInternalResponse()
                    {
                        NodeId = dataList.NodeId,
                        NodeName = ndidNodeName.MarketingNameEn,
                        IndustryCode = ndidNodeName.IndustryCode,
                        CompanyCode = ndidNodeName.CompanyCode
                    };

                    var idp = (await _idpRepository.QueryDefinitionAsync(i => i.Where(c => c.NodeId == dataList.NodeId))).FirstOrDefault();
                    if (idp != null)
                    {
                        item.AppName = idp.AppName;
                        item.NodeImage = idp.NodeImage;
                        item.Information = idp.Information;
                    }

                    if (!onboardNodeIds.Contains(dataList.NodeId))
                    {
                        if (dataList.OnTheFlySupport)
                        {
                            onTheFlySupport.Add(item);
                        }
                        else
                        {
                            nonNdidList.Add(item);
                        }
                    }
                }
                _logger.Information($"finished process set onTheFlySupport, nonNdidList from inquire/idp");
            }

            // Empty nonNdidList if either readyToUseList or onTheFlySupport is not empty
            if (readyToUseList.Any() || onTheFlySupport.Any())
            {
                nonNdidList.Clear();
            }

            foreach (var data in readyToUseList.Concat(onTheFlySupport).Concat(nonNdidList))
            {
                await InsertOrUpdateIdp(MapToIdpResponse(data));
            }

            // Check if all readyToUseList, onTheFlySupport and nonNdidList are empty
            if (!readyToUseList.Any() && !onTheFlySupport.Any() && !nonNdidList.Any())
            {
                _logger.Information("Both ReadyToUseList and OnTheFlySupport are empty. Querying nonNdidList from IDP table.");

                try
                {
                    // Query the idp table
                    var additionalIdps = await _idpRepository.QueryDefinitionAsync(i => i.Where(x => x.NodeId != null));

                    foreach (var idp in additionalIdps)
                    {
                        var additionalIdpResponse = new IdpInternalResponse
                        {
                            NodeId = idp.NodeId,
                            NodeName = idp.NodeName,
                            AppName = idp.AppName,
                            NodeImage = idp.NodeImage,
                            Information = idp.Information,
                        };

                        nonNdidList.Add(additionalIdpResponse);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("Failed to query IDPs: {ErrorMessage}", ex.Message);
                }
            }

            return new GetNdidIdpsQueryResult()
            {
                ReadyToUseList = readyToUseList.Select(MapToIdpResponse).ToList(),
                OnTheFlySupport = onTheFlySupport.Select(MapToIdpResponse).ToList(),
                NoNdid = nonNdidList.Select(MapToIdpResponse).ToList()
            };
        }

        private async Task InsertOrUpdateIdp(IdpResponse idpData)
        {
            _logger.Information($"Start InsertOrUpdateIdp nodeId = {idpData.NodeId} and NodeName = {idpData.NodeName}");
            var idp = (await _idpRepository.QueryDefinitionAsync(i => i.Where(c => c.NodeId == idpData.NodeId))).FirstOrDefault();
            if (idp != null)
            {
                _logger.Information($"before update InsertOrUpdateIdp idp.NodeId = {idp.NodeId} and NodeName = {idp.NodeId}");
                if (!idp.NodeName.Equals(idpData.NodeName))
                {
                    _logger.Information($"before update in InsertOrUpdateIdp nodename = {idpData.NodeName}");
                    idp.NodeName = idpData.NodeName;
                    await _idpRepository.UpdateEntityAsync(idp);
                    _logger.Information($"after update in InsertOrUpdateIdp nodename = {idpData.NodeName}");
                }
            }
            else
            {
                var idpInsertData = new Idp()
                {
                    Id = Guid.NewGuid().ToString("N"),
                    NodeId = idpData.NodeId,
                    NodeName = idpData.NodeName,
                    AppName = idpData.AppName,
                    NodeImage = idpData.NodeImage,
                    Information = idpData.Information
                };
                _logger.Information($"before insert in InsertOrUpdateIdp data: {idpInsertData}");
                await _idpRepository.CreateEntityAsync(idpInsertData);
                _logger.Information($"after insert in InsertOrUpdateIdp");
            }
        }

        private async Task<NdidGetListResponse> CallInquireOnboardIdp(string body, CancellationToken cancellationToken)
        {
            _logger.Information($"body for call CallInquireOnboardIdp : {body}");
            var result = await _mediator.Send(new GetRpInquiryQuery.GetRpInquiryQuery()
            {
                Body = body,
                EndPoint = EndPointOnboard
            }, cancellationToken);
            var resultString = _jsonSerializer.Serialize(result);
            var resultObject = _jsonSerializer.Deserialize<NdidGetListResponse>(resultString);

            _logger.Information($"after call Onboard api resultObject response_code and response_desc : {resultObject.Header.ResponseCode} {resultObject.Header.ResponseDesc} ");
            return resultObject;
        }

        private async Task<NdidGetListResponse> CallInquireIdp(string body, CancellationToken cancellationToken)
        {
            _logger.Information($"body for call CallInquireIdp : {body}");
            var result = await _mediator.Send(new GetRpInquiryQuery.GetRpInquiryQuery()
            {
                Body = body,
                EndPoint = EndPointInquire
            }, cancellationToken);
            var resultString = _jsonSerializer.Serialize(result);
            var resultObject = _jsonSerializer.Deserialize<NdidGetListResponse>(resultString);
            _logger.Information($"after call inquire/idp api resultObject response_code and response_desc : {resultObject.Header.ResponseCode} {resultObject.Header.ResponseDesc} ");
            return resultObject;
        }

        private async Task<NdidAsGetListResponse> CallInquireAs(string body, CancellationToken cancellationToken)
        {
            _logger.Information($"body for call CallInquireAs : {body}");
            var result = await _mediator.Send(new GetRpInquiryQuery.GetRpInquiryQuery()
            {
                Body = body,
                EndPoint = EndPointAs
            }, cancellationToken);
            var resultString = _jsonSerializer.Serialize(result);
            var resultObject = _jsonSerializer.Deserialize<NdidAsGetListResponse>(resultString);
            _logger.Information($"after call inquire/as api resultObject response_code and response_desc : {resultObject.Header.ResponseCode} {resultObject.Header.ResponseDesc} ");
            return resultObject;
        }

        private string GetRequestOnboardBody(string identifier)
        {
            var requestBody = GetBodyOnboardObject(identifier);
            return _jsonSerializer.Serialize<object>(requestBody);
        }

        private string GetRequestInquireBody(string identifier)
        {
            var requestBody = GetBodyInquireObject(identifier);
            return _jsonSerializer.Serialize<object>(requestBody);
        }

        private NdidRequest GetBodyOnboardObject(string identifier)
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
                Mode = _ndidRpOptions.Value.Mode,
                FilterForNodeId = _ndidRpOptions.Value.PartnerNodeId
            };
        }

        private NdidRequest GetBodyInquireObject(string identifier)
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
                FilterForNodeId = _ndidRpOptions.Value.PartnerNodeId
            };
        }

        private string GetRequestAsBody(string identifier)
        {
            var requestBody = GetBodyAsObject(identifier);
            return _jsonSerializer.Serialize<object>(requestBody);
        }

        private NdidAsRequest GetBodyAsObject(string identifier)
        {
            var requestTransId = GetTransId();
            return new NdidAsRequest()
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
                ServiceId = ServiceId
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

        private IdpResponse MapToIdpResponse(IdpInternalResponse internalResponse)
        {
            return new IdpResponse
            {
                NodeId = internalResponse.NodeId,
                NodeName = internalResponse.NodeName,
                AppName = internalResponse.AppName,
                NodeImage = internalResponse.NodeImage,
                Information = internalResponse.Information
            };
        }
    }
}
