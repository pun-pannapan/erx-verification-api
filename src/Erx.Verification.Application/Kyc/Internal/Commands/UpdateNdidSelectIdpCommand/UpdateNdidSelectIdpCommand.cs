using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Queries.GetRpInquiryQuery;
using Erx.Verification.Application.Options;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Security;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidSelectIdpCommand
{
    public class UpdateNdidSelectIdpCommand : UpdateKycApplicationRequest, IRequest<UpdateNdidSelectIdpCommandResult>
    {
        public string NodeId { get; set; }
        public bool IsUpgradeNdidSelectIdps { get; set; }
        public string? Lanquage { get; set; }
    }

    internal class UpdateNdidSelectIdpCommandHandler : IRequestHandler<UpdateNdidSelectIdpCommand, UpdateNdidSelectIdpCommandResult>
    {
        private const string EndPointRequest = "v1/ndidrp/request";
        private const string EndPointAs = "v1/ndidrp/inquire/as";
        private const string NameSpace = "citizen_id";
        private const string ServiceId = "001.cust_info_001";
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IVerificationRepository<Idp> _idpRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IExchangeRepository<VerificationModel> _exchangeRepository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IOptions<NdidRPOptions> _ndidRpOptions;
        private readonly ILogger _logger;
        private readonly IJsonSerializer _jsonSerializer;

        public UpdateNdidSelectIdpCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IVerificationRepository<Idp> idpRepository,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IExchangeRepository<VerificationModel> exchangeRepository,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider,
            IOptions<NdidRPOptions> ndidRpOptions,
            ILogger logger,
            IJsonSerializer jsonSerializer)
        {
            _kycRepository = kycRepository;
            _idpRepository = idpRepository;
            _investorV2Repository = investorV2Repository;
            _exchangeRepository = exchangeRepository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
            _ndidRpOptions = ndidRpOptions;
            _logger = logger;
            _jsonSerializer = jsonSerializer;
        }

        public async Task<UpdateNdidSelectIdpCommandResult> Handle(UpdateNdidSelectIdpCommand request, CancellationToken cancellationToken)
        {
            var application = await _kycRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            if (application == null)
            {
                throw new NullReferenceException("Application Not Found");
            }

            if (application.NationalIdCard == null)
            {
                throw new InvalidParameterException("Require Thai NationalId Card To Proceed");
            }

            var ndid = (await _idpRepository.QueryAsync(c => c.NodeId == request.NodeId)).FirstOrDefault();

            var identifier = application.NationalIdCard?.OcrFront?.IdNumber?.Replace(" ", "")
                              ?? application.NationalIdCard?.IdCardNumber?.Replace(" ", "")
                              ?? default(string);

            if (string.IsNullOrEmpty(identifier))
                throw new NullReferenceException("Identifier Not Found");

            var identityThirdParty = new Domain.Models.Verification.Kyc.IdentityThirdParty
            {
                Ndid = new Ndid()
            };
            List<string> asNodeIds = new List<string>();

            try
            {
                // Call the inquire AS service
                var bodyAs = GetRequestAsBody(identifier);
                var idpName = ndid.NodeName.Trim();
                var idpNameTH = ndid.NodeNameTH?.Trim() ?? idpName;

                _logger.Information("Calling CallInquireAs with body: {BodyAs}", bodyAs);
                var resultAsObject = await CallInquireAs(bodyAs, cancellationToken);

                if (resultAsObject != null)
                {
                    _logger.Information("CallInquireAs response: {@ResultAsObject}", resultAsObject);

                    asNodeIds = resultAsObject.DataRequestLists?
                        .Where(x => string.Equals(x.NodeName.MarketingNameEn.Trim(),
                                                    idpName,
                                                    StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.NodeId)
                        .ToList() ?? new List<string>();

                    _logger.Information("AS Node IDs found: {@AsNodeIds}", asNodeIds);
                }
                else
                {
                    _logger.Warning("CallInquireAs returned null response");
                }

                identityThirdParty.Ndid.AsIdList = asNodeIds;

                var datetime = _dateTimeProvider.ThaiTime;
                var ticks = datetime.Ticks.ToString();
                var erxReferenceId = GenERXReferenceId();
                identityThirdParty.Ndid.Idp = ndid;
                identityThirdParty.Ndid.ERXReferenceId = erxReferenceId;
                identityThirdParty.Ndid.Identifier = identifier;
                identityThirdParty.Ndid.NameSpace = NameSpace;
                identityThirdParty.Ndid.Status = 100;
                identityThirdParty.Ndid.StatusNameDisplay = NdidStatusDisplayName.Pending;
                identityThirdParty.Ndid.TransactionDateTime = datetime;
                identityThirdParty.Ndid.IsAcceptedNdidTermsAndConditions = true;
                //update the request message
                identityThirdParty.Ndid.RequestMessage = new NdidMessage
                {
                    Th = string.Format(@"ท่านกำลังยืนยันตัวตนเพื่อใช้ตามวัตถุประสงค์ของบริษัท อีอาร์เอ็กซ์ จำกัด และประสงค์ให้ส่งข้อมูลจาก {0}", idpNameTH),
                    En = string.Format(@"You are verifying your identity for the purpose of ERX Company Limited and requiring to submit information from {0}", idpName)
                };

                //get the request body need to update request message
                var sendingRequestMessage = (request.Lanquage != null && request.Lanquage == "En") ?
                                            identityThirdParty.Ndid.RequestMessage.En :
                                            identityThirdParty.Ndid.RequestMessage.Th;

                sendingRequestMessage += string.Format(" (Transaction Ref: {0})", erxReferenceId);
                var requestJson = GetRequestBody(identifier, request.NodeId, application, asNodeIds, sendingRequestMessage);
                var body = _jsonSerializer.Serialize(requestJson);

                var result = await _mediator.Send(new GetRpInquiryQuery
                {
                    Body = body,
                    EndPoint = EndPointRequest
                }, cancellationToken);

                _logger.Information("Update Ndid select Idp command application id : {@application_id}", application.Id);
                var result_string = _jsonSerializer.Serialize(result);
                _logger.Information("Get Rp inquiry query result: {@result_string}", result_string);

                if (result != null && TryParseResponseContent(result.ToString(), out var responseContent))
                {
                    identityThirdParty.Ndid.RequestId = responseContent.request_id;
                    identityThirdParty.Ndid.ReferenceId = responseContent.reference_id;
                    application.CurrentVerificationLevel = 1;
                }
                else
                {
                    _logger.Error("Failed to call NDID RP request endpoint. Result: {Result}", result);
                    throw new Exception("Failed to call NDID RP request endpoint");
                }

                application.IdentityThirdParty = identityThirdParty;
                var identity_thidparty_string = _jsonSerializer.Serialize(application.IdentityThirdParty);
                _logger.Information("logging update application thrid party : {@identity_thidparty_string}", identity_thidparty_string);

                application.LastUpdateDateTime = _dateTimeProvider.UtcNow;
                application.State = Enum.Parse<KycState>(request.NextState);
                await _kycRepository.UpdateEntityAsync(application);
                await UpdateVerificationLevel(request.OktaId, identityThirdParty);
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to call the inquire AS service. Exception: {Exception}", ex);
            }

            return new UpdateNdidSelectIdpCommandResult();
        }

        private string GenERXReferenceId()
        {
            var random = new Random();
            var myRandomNumber = random.Next(100000000, 999999999);
            return myRandomNumber.ToString();
        }

        private async Task UpdateVerificationLevel(string oktaId, Domain.Models.Verification.Kyc.IdentityThirdParty identityThirdParty)
        {
            var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == oktaId))).FirstOrDefault();

            if (investorV2 != null)
            {
                investorV2.IdentityThirdParty = identityThirdParty;
                //it sould update when approve only
                //investorV2.ApexPrimaryAccountVerificationLevel = 1;
                await _investorV2Repository.UpdateEntityAsync(investorV2);
            }
            else
            {
                _logger.Information("UpdateNdidSelectIdpCommand, donot find information in investorV2 oktaId:{oktaId}", oktaId);
            }
        }

        private object GetRequestBody(string identifier, string nodeId, KycApplication application, List<string> asNodeIds, string sendingRequestMessage)
        {
            var requestTransId = GetTransId();
            var datetime = _dateTimeProvider.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
            var asIdList = asNodeIds != null && asNodeIds.Any()
                ? asNodeIds
                : new List<string>();

            return new
            {
                header = new
                {
                    request_tran_id = requestTransId,
                    request_datetime = datetime,
                    partner_id = _ndidRpOptions.Value.PartnerId,
                    partner_secret = _ndidRpOptions.Value.PartnerSecret
                },
                partner_node_id = _ndidRpOptions.Value.PartnerNodeId,
                @namespace = NameSpace,
                identifier = identifier,
                mode = _ndidRpOptions.Value.Mode,
                idp_id_list = new[] { nodeId },
                data_request_list = new[]
                {
                    new
                    {
                        service_id = ServiceId,
                        as_id_list = asIdList,
                        min_as = 1,
                        request_params = ""
                    }
                },
                request_message = sendingRequestMessage,
                min_ial = _ndidRpOptions.Value.MinIal,
                min_aal = _ndidRpOptions.Value.MinAal,
                min_idp = 1,
                request_timeout = 3600,
                bypass_identity_check = true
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

        private async Task<NdidAsGetListResponse> CallInquireAs(string body, CancellationToken cancellationToken)
        {
            _logger.Information($"body for call CallInquireAs : {body}");
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = EndPointAs
            }, cancellationToken);
            var resultString = _jsonSerializer.Serialize(result);
            var resultObject = _jsonSerializer.Deserialize<NdidAsGetListResponse>(resultString);

            // Parse node_name strings into NodeName objects
            foreach (var item in resultObject.DataRequestLists)
            {
                try
                {
                    item.NodeName = JsonSerializer.Deserialize<NodeName>(item.NodeNameString);
                }
                catch (JsonException ex)
                {
                    _logger.Error("Failed to deserialize NodeName. Exception: {Exception}, NodeNameString: {NodeNameString}", ex, item.NodeNameString);
                    throw;
                }
            }

            _logger.Information($"after call inquire/as api resultObject response_code and response_desc : {resultObject.Header.ResponseCode} {resultObject.Header.ResponseDesc} ");
            return resultObject;
        }

        private bool TryParseResponseContent(string resultString, out ResponseContent responseContent)
        {
            try
            {
                responseContent = _jsonSerializer.Deserialize<ResponseContent>(resultString);
                return responseContent != null;
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to deserialize response content. Exception: {Exception}, Result: {Result}", ex, resultString);
                responseContent = null;
                return false;
            }
        }
    }

    public class ResponseContent
    {
        public string request_id { get; set; }
        public string reference_id { get; set; }
    }
}
