using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpCallBackRequestCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpCallBackResponseCommand;
using Erx.Verification.Application.Kyc.Internal.Queries.GetRpInquiryQuery;
using Erx.Verification.Application.Options;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.Rp;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Webhook.Commands.RPRequestCommand
{
    public class RpRequestCommand : IRequest<RpRequestCommandResult>
    {
        public string Body { get; set; }
        public string EndPoint { get; set; }
    }

    internal class RPRequestCommandHandler : IRequestHandler<RpRequestCommand, RpRequestCommandResult>
    {
        private const string _createRequestResult = "create_request_result";
        private const string _closeRequestResult = "close_request_result";
        private const string _requestStatus = "request_status";
        private const string _error = "error";
        private readonly IRpService _rpService;
        private readonly IVerificationRepository<RpCallbackRequest> _rpRequestRepository;
        private readonly IVerificationRepository<RPCallbackResponse> _rpResponseRepository;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<VerificationModel> _investorVerificationRepository;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly IOptions<NdidRPOptions> _ndidRpOptions;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;

        public RPRequestCommandHandler(IRpService rpService,
            IVerificationRepository<RpCallbackRequest> rpRepository,
            IVerificationRepository<RPCallbackResponse> rpResponseRepository,
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<VerificationModel> investorVerificationRepository,
            IJsonSerializer jsonSerializer,
            IDateTimeProvider dateTimeProvider,
            IMediator mediator,
            IOptions<NdidRPOptions> ndidRPOptions,
            ILogger logger,
            IConfiguration configuration)
        {
            _rpService = rpService;
            _rpRequestRepository = rpRepository;
            _rpResponseRepository = rpResponseRepository;
            _kycRepository = kycRepository;
            _investorRepository = investorRepository;
            _investorVerificationRepository = investorVerificationRepository;
            _jsonSerializer = jsonSerializer;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
            _ndidRpOptions = ndidRPOptions;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<RpRequestCommandResult> Handle(RpRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _jsonSerializer.TryDeserialize<RpCallbackRequest>(request.Body, out var rpRequest);
                await LogRpRequest(request, cancellationToken);

                if (!_rpService.IsValidRequest(request.Body))
                {
                    var resFail = await _rpService.GetFailResult(request.Body);
                    await LogRPResponse(resFail, request.EndPoint, cancellationToken);
                    return resFail;
                }

                var requestId = rpRequest.RequestId;
                var requestType = rpRequest.Type;

                Boolean handleNdidResult = false;
                var kycApplication = (await _kycRepository.QueryDefinitionAsync(k => k.Where(c => c.IdentityThirdParty.Ndid.RequestId == requestId))).FirstOrDefault();
                if (kycApplication != null)
                {
                    var investor = (await _investorRepository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == kycApplication.OktaId))).FirstOrDefault();

                    VerificationModel investorVerification = null;
                    if (investor != null)
                    {
                        investorVerification = (await _investorVerificationRepository.QueryDefinitionAsync(k => k.Where(c => c.InvestorId == investor.Id))).OrderByDescending(v => v.LastUpdateDateTime).FirstOrDefault();
                    }
                    handleNdidResult = await HandleNdidCallBack(kycApplication, investorVerification, rpRequest, cancellationToken);
                }

                if (handleNdidResult)
                {
                    return new RpRequestCommandResult() { Header = new RPRequestCommandResultHeader() };
                }

                var result = await _rpService.GetSuccessResult(request.Body);
                await LogRPResponse(result, request.EndPoint, cancellationToken);
                return result;
            }
            catch (Exception exception)
            {
                var result = CreateExceptionResultAsync(request, exception);
                await LogRPResponse(result, request.EndPoint, cancellationToken);
                return result;
            }
        }

        /*
         * Handle both the NDID callbacks for both new users and existing users
         *  Return:
         *  true: indicate the calling function needs to return new RpRequestCommandResult
         *  false: indicate normal function completion and the calling function just continues
         */
        private async Task<Boolean> HandleNdidCallBack(KycApplication kycApplication, VerificationModel investorVerification, RpCallbackRequest rpRequest, CancellationToken cancellationToken)
        {
            var requestId = rpRequest.RequestId;
            var requestType = rpRequest.Type;

            if (kycApplication != null)
            {
                var oktaId = kycApplication.OktaId;
                var status = 100;
                var statusDisplayName = NdidStatusDisplayName.Pending;
                var statusName = default(string);
                var statusNdid = default(string);
                var errorCode = rpRequest.Error?.Code;
                var errorMessage = rpRequest.Error?.Message;

                if (requestType == _createRequestResult)
                {
                    status = 100;
                    statusName = nameof(NdidStatus.Pending);
                    statusNdid = nameof(NdidStatus.Pending);
                    if (investorVerification != null) investorVerification.Status = VerificationStatus.Incomplete;
                }
                else if (requestType == _closeRequestResult)
                {
                    status = 499;
                    statusDisplayName = NdidStatusDisplayName.Cancelled;
                    statusName = nameof(NdidStatus.Cancelled);
                    statusNdid = nameof(NdidStatus.Cancelled);

                    kycApplication.CurrentVerificationLevel = 1;
                    if (investorVerification != null) investorVerification.Status = VerificationStatus.Incomplete;
                }
                else if (requestType == _error)
                {
                    status = 400;
                    statusDisplayName = NdidStatusDisplayName.Error;
                    statusName = nameof(NdidStatus.Errored);
                    statusNdid = nameof(NdidStatus.Errored);
                    if (investorVerification != null) investorVerification.Status = VerificationStatus.Incomplete;

                    if (kycApplication.IdentityThirdParty.Ndid.ErrorMessage == null)
                    {
                        kycApplication.IdentityThirdParty.Ndid.ErrorMessage = new NdidMessage();
                    }

                    kycApplication.IdentityThirdParty.Ndid.ErrorMessage.Th = string.Format("{0}:{1}", rpRequest.Error.Code, rpRequest.Error.Message);
                    kycApplication.IdentityThirdParty.Ndid.ErrorMessage.En = string.Format("{0}:{1}", rpRequest.Error.Code, rpRequest.Error.Message);

                    // Update the state to NdidSelectIdps when an error is returned.
                    kycApplication.State = KycState.NdidSelectIdps;

                }
                else if (requestType == _requestStatus)
                {
                    status = GetStatus(rpRequest.Status);
                    statusDisplayName = GetStatusDisplayName(rpRequest.Status);
                    statusName = GetStatusName(rpRequest.Status);
                    statusNdid = GetNdidStatus(rpRequest.Status);

                    // Call close/request endpoint if statusNdid is rejected or complicated and closed is false
                    if ((statusNdid == nameof(NdidStatus.Rejected) || statusNdid == nameof(NdidStatus.Complicated)) && rpRequest.Closed == false)
                    {
                        if (investorVerification != null) investorVerification.Status = VerificationStatus.Rejected;
                        await CallCloseRequestEndpoint(kycApplication.IdentityThirdParty, cancellationToken);
                    }

                    // Call inquire/data service if status is completed
                    else if (status == 200 && rpRequest.Closed == true)
                    {
                        /*
                            If knowledge test is complete then update the status to PENDING 
                            Else update the status to INCOMPLETE
                        */
                        if (investorVerification != null)
                        {
                            if (kycApplication.KnowledgeTest == null || kycApplication.KnowledgeTest.IsKnowledgeTestCompleted == null)
                            {
                                investorVerification.Status = VerificationStatus.Incomplete;
                            }
                            else
                            {
                                investorVerification.Status = (bool)kycApplication.KnowledgeTest.IsKnowledgeTestCompleted ? VerificationStatus.Pending : VerificationStatus.Incomplete;
                            }
                        }

                        await CallInquireDataEndpoint(kycApplication.IdentityThirdParty, cancellationToken);

                        // Next state is Address
                        kycApplication.State = KycState.Address;
                    }

                    // Assign errorCode to ErrorMessage
                    else if (statusNdid == nameof(NdidStatus.Errored))
                    {
                        investorVerification.Status = VerificationStatus.Incomplete;

                        try
                        {
                            bool errorCodeFound = false;

                            if (rpRequest.ResponseList != null && rpRequest.ResponseList.Any())
                            {
                                var firstResponse = rpRequest.ResponseList.FirstOrDefault(r => r.ErrorCode != 0);
                                if (firstResponse != null)
                                {
                                    errorCode = firstResponse.ErrorCode;
                                    errorCodeFound = true;
                                }
                            }

                            if (!errorCodeFound && rpRequest.DataRequestList != null && rpRequest.DataRequestList.Any())
                            {
                                var firstDataResponse = rpRequest.DataRequestList
                                    .SelectMany(dr => dr.ResponseList)
                                    .FirstOrDefault(r => r.ErrorCode.HasValue && r.ErrorCode.Value != 0);

                                if (firstDataResponse != null)
                                {
                                    errorCode = firstDataResponse.ErrorCode.Value;
                                    errorCodeFound = true;
                                }
                            }

                            if (kycApplication.IdentityThirdParty.Ndid.ErrorMessage == null)
                            {
                                kycApplication.IdentityThirdParty.Ndid.ErrorMessage = new NdidMessage();
                            }

                            var errorMessages = GetErrorMessages(errorCode.ToString());
                            kycApplication.IdentityThirdParty.Ndid.ErrorMessage.Th = string.Format("{0}:{1}", errorCode, errorMessages.th);
                            kycApplication.IdentityThirdParty.Ndid.ErrorMessage.En = string.Format("{0}:{1}", errorCode, errorMessages.en);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error("Failed to process errored status: {Exception}", ex);
                        }
                    }
                }
                else
                {
                    return true;
                }

                // Record request details
                if (kycApplication.IdentityThirdParty.Ndid.RequestDetails == null)
                {
                    kycApplication.IdentityThirdParty.Ndid.RequestDetails = new List<NdidRequestDetail>();
                }

                // Add the request detail
                kycApplication.IdentityThirdParty.Ndid.RequestDetails.Add(new NdidRequestDetail
                {
                    RequestType = requestType,
                    RequestId = rpRequest.RequestId,
                    StatusNdid = rpRequest.Status,
                    Closed = rpRequest.Closed,
                    TimedOut = rpRequest.TimedOut,
                    TransactionDateTime = _dateTimeProvider.UtcNow,
                    ErrorCode = errorCode,
                    ErrorMessage = errorMessage
                });

                // Update status only if the existing status is 1 or 100
                if (kycApplication.IdentityThirdParty.Ndid.Status == 1 || kycApplication.IdentityThirdParty.Ndid.Status == 100)
                {
                    kycApplication.IdentityThirdParty.Ndid.Status = status;
                    kycApplication.IdentityThirdParty.Ndid.StatusNameDisplay = statusDisplayName;
                    kycApplication.IdentityThirdParty.Ndid.StatusName = statusName;
                    kycApplication.IdentityThirdParty.Ndid.StatusNdid = statusNdid;
                }

                kycApplication.IdentityThirdParty.Ndid.InternalRpRequestId = rpRequest.Id;
                await _kycRepository.UpdateEntityAsync(kycApplication);

                if (investorVerification != null)
                {
                    await _investorVerificationRepository.UpdateEntityAsync(investorVerification);
                }

                var investor = (await _investorRepository.QueryDefinitionAsync(k => k.Where(c => c.OktaId == oktaId))).FirstOrDefault();
                if (investor != null && investor.identityThirdParty != null)
                {
                    if (requestType == _closeRequestResult)
                        investor.RiskLevel = 1;

                    if (requestType == _error)
                    {
                        if (investor.identityThirdParty.Ndid.ErrorMessage == null)
                        {
                            investor.identityThirdParty.Ndid.ErrorMessage = new NdidMessage();
                        }

                        investor.identityThirdParty.Ndid.ErrorMessage.Th = string.Format("{0}:{1}", rpRequest.Error.Code, rpRequest.Error.Message);
                        investor.identityThirdParty.Ndid.ErrorMessage.En = string.Format("{0}:{1}", rpRequest.Error.Code, rpRequest.Error.Message);
                    }
                    // Update status only if the existing status is 1 or 100
                    if (investor.identityThirdParty.Ndid.Status == 1 || investor.identityThirdParty.Ndid.Status == 100)
                    {
                        investor.identityThirdParty.Ndid.Status = status;
                        investor.identityThirdParty.Ndid.StatusNameDisplay = statusDisplayName;
                        investor.identityThirdParty.Ndid.StatusName = statusName;
                        investor.identityThirdParty.Ndid.StatusNdid = statusNdid;
                    }
                    investor.identityThirdParty.Ndid.InternalRpRequestId = rpRequest.Id;
                    await _investorRepository.UpdateEntityAsync(investor);
                }
            }

            return false;
        }

        private async Task CallCloseRequestEndpoint(IdentityThirdParty identityThirdParty, CancellationToken cancellationToken)
        {
            // Prepare the request body for closing the NDID request
            var requestTransId = GetTransId();
            var requestDatetime = _dateTimeProvider.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
            var obj = new
            {
                header = new
                {
                    request_tran_id = requestTransId,
                    request_datetime = requestDatetime,
                    partner_id = _ndidRpOptions.Value.PartnerId,
                    partner_secret = _ndidRpOptions.Value.PartnerSecret
                },
                partner_node_id = _ndidRpOptions.Value.PartnerNodeId,
                @namespace = "citizen_id",
                identifier = identityThirdParty.Ndid.Identifier,
                reference_id = identityThirdParty.Ndid.ReferenceId,
                request_id = identityThirdParty.Ndid.RequestId
            };

            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/close/request"
            }, cancellationToken);

            if (result == null || !TryParseCloseResponse(result.ToString(), out var responseContent))
            {
                _logger.Error("Failed to call NDID RP close request endpoint. Result: {Result}", result);
                throw new Exception("Failed to call NDID RP close request endpoint");
            }

            if (responseContent.header.response_code != "0000")
            {
                _logger.Error("NDID RP close request failed. Response code: {ResponseCode}, Description: {ResponseDesc}",
                    responseContent.header.response_code, responseContent.header.response_desc);
                throw new Exception("NDID RP close request failed");
            }
        }

        //private async Task CallInquireDataEndpoint(KycApplication kycApplication, CancellationToken cancellationToken)
        private async Task CallInquireDataEndpoint(IdentityThirdParty identityThirdParty, CancellationToken cancellationToken)
        {
            // RP Request with complete status with RP callback function
            identityThirdParty.Ndid.VerifyBy = "NDID";

            // Prepare the request body for inquiring the NDID data
            var inquiryRequestTransId = GetTransId();
            var inquiryRequestDatetime = _dateTimeProvider.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
            var inquiryObj = new
            {
                header = new
                {
                    request_tran_id = inquiryRequestTransId,
                    request_datetime = inquiryRequestDatetime,
                    partner_id = _ndidRpOptions.Value.PartnerId,
                    partner_secret = _ndidRpOptions.Value.PartnerSecret
                },
                partner_node_id = _ndidRpOptions.Value.PartnerNodeId,
                @namespace = "citizen_id",
                identifier = identityThirdParty.Ndid.Identifier,
                reference_id = identityThirdParty.Ndid.ReferenceId,
                request_id = identityThirdParty.Ndid.RequestId
            };

            var inquiryBody = _jsonSerializer.Serialize(inquiryObj);
            var inquiryResult = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = inquiryBody,
                EndPoint = "v1/ndidrp/inquire/data"
            }, cancellationToken);

            if (inquiryResult == null || !TryParseInquiryResponse(inquiryResult.ToString(), out var inquiryResponseContent))
            {
                _logger.Error("Failed to call NDID RP inquiry data endpoint. Result: {Result}", inquiryResult);
                throw new Exception("Failed to call NDID RP inquiry data endpoint");
            }

            if (inquiryResponseContent.header.response_code != "0000")
            {
                _logger.Error("NDID RP inquiry data request failed. Response code: {ResponseCode}, Description: {ResponseDesc}",
                    inquiryResponseContent.header.response_code, inquiryResponseContent.header.response_desc);
                throw new Exception("NDID RP inquiry data request failed");
            }

            // Store only necessary data and populate CustomerInfoList
            identityThirdParty.Ndid.CustomerInfoList = inquiryResponseContent.data_request_list.Select(dr => dr.data).ToList();

            // Deserialize the first item in CustomerInfoList to CustomerInfo object
            var customerInfoJson = identityThirdParty.Ndid.CustomerInfoList.FirstOrDefault();

            if (!string.IsNullOrEmpty(customerInfoJson))
            {
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        PropertyNameCaseInsensitive = true
                    };

                    var customerInfoData = JsonSerializer.Deserialize<CustomerInfo>(customerInfoJson, options);

                    if (customerInfoData != null)
                    {
                        customerInfoData.CustomerInfoTh ??= new CustomerInfoTh();
                        customerInfoData.CustomerInfoEn ??= new CustomerInfoEn();
                        customerInfoData.Identifier ??= new Identifier();
                        customerInfoData.CustomerAddressIdCard ??= new CustomerAddress();
                        customerInfoData.CustomerAddressContact ??= new CustomerContactAddress();
                        customerInfoData.CustomerOccupation ??= new CustomerOccupation();
                        customerInfoData.OfficeAddress ??= new OfficeAddress();
                        customerInfoData.CustomerContact ??= new CustomerContact();
                    }

                    identityThirdParty.Ndid.CustomerInfo = customerInfoData;
                }
                catch (JsonException ex)
                {
                    _logger.Error("JSON Deserialization Error: {Exception}", ex);
                }
            }
            else
            {
                _logger.Information("CustomerInfoJson is null or empty");

                identityThirdParty.Ndid.CustomerInfo = new CustomerInfo
                {
                    CustomerInfoTh = new CustomerInfoTh(),
                    CustomerInfoEn = new CustomerInfoEn(),
                    Identifier = new Identifier(),
                    CustomerAddressIdCard = new CustomerAddress(),
                    CustomerAddressContact = new CustomerContactAddress(),
                    CustomerOccupation = new CustomerOccupation(),
                    OfficeAddress = new OfficeAddress(),
                    CustomerContact = new CustomerContact()
                };
            }
        }

        private RpRequestCommandResult CreateExceptionResultAsync(RpRequestCommand request, Exception exception)
        {
            var partnerTransactionUserId = default(string);
            var partnerId = default(string);
            var statusCode = RpStatusCode.ServerError;
            var errorCode = RpErrorCode.CallServiceFail;
            var errorDesc = string.Format("{0}:{1}", RpErrorDescription.CallServiceFail, exception.Message);
            try
            {
                _jsonSerializer.TryDeserialize<RpCallbackRequest>(request.Body, out var reRequest);
                partnerTransactionUserId = reRequest.PartnerTxnUid;
                partnerId = reRequest.PartnerId;
            }
            catch
            {
                partnerTransactionUserId = "can not parse the request body"; //parse request body error
                partnerId = _ndidRpOptions.Value.PartnerId; //default value
                statusCode = RpStatusCode.BadRequest;
                errorCode = RpErrorCode.DataIsnotWellFormed;
                errorDesc = RpErrorDescription.DataIsnotWellFormed;
            }

            var header = new RPRequestCommandResultHeader()
            {
                PartnerTransactionUserId = partnerTransactionUserId,
                PartnerId = partnerId,
                StatusCode = statusCode,
                ErrorCode = errorCode,
                ErrorDesc = errorDesc,
                ResponseDt = _dateTimeProvider.ThaiTime.ToString("yyyy-MM-ddTHH:mm:ss+07:00")
            };

            var result = new RpRequestCommandResult()
            {
                Header = header
            };
            return result;
        }

        private async Task LogRpRequest(RpRequestCommand rpCallBackRequest, CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateRpCallBackRequestCommand
            {
                Body = rpCallBackRequest.Body,
                Endpoint = rpCallBackRequest.EndPoint
            }, cancellationToken);
        }
        private async Task LogRPResponse(RpRequestCommandResult result, string endpoint, CancellationToken cancellationToken)
        {
            var responseBody = _jsonSerializer.Serialize(result);
            await _mediator.Send(new UpdateRpCallBackResponseCommand
            {
                Body = responseBody,
                Endpoint = endpoint
            }, cancellationToken);
        }

        private string GetStatusDisplayName(string status)
        {
            var ndidStatus = NdidStatusDisplayName.Request;
            var convertStatus = Enum.Parse<NdidStatus>(status, true);
            switch (convertStatus)
            {
                case (NdidStatus.Pending):
                    ndidStatus = NdidStatusDisplayName.Pending;
                    break;
                case (NdidStatus.Confirmed):
                    ndidStatus = NdidStatusDisplayName.Pending;
                    break;
                case (NdidStatus.Completed):
                    ndidStatus = NdidStatusDisplayName.Success;
                    break;
                case (NdidStatus.Rejected):
                    ndidStatus = NdidStatusDisplayName.Rejected;
                    break;
                case (NdidStatus.Complicated):
                    ndidStatus = NdidStatusDisplayName.Pending;
                    break;
                case (NdidStatus.PartialCompleted):
                    ndidStatus = NdidStatusDisplayName.Pending;
                    break;
                case (NdidStatus.Errored):
                    ndidStatus = NdidStatusDisplayName.Error;
                    break;
                case (NdidStatus.Cancelled):
                    ndidStatus = NdidStatusDisplayName.Cancelled;
                    break;
            }
            return ndidStatus;
        }

        private int GetStatus(string status)
        {
            var ndidStatus = 1;
            var convertStatus = Enum.Parse<NdidStatus>(status, true);
            switch (convertStatus)
            {
                case (NdidStatus.Pending):
                    ndidStatus = 100;
                    break;
                case (NdidStatus.Confirmed):
                    ndidStatus = 100;
                    break;
                case (NdidStatus.Completed):
                    ndidStatus = 200;
                    break;
                case (NdidStatus.Rejected):
                    ndidStatus = 401;
                    break;
                case (NdidStatus.Complicated):
                    ndidStatus = 100;
                    break;
                case (NdidStatus.PartialCompleted):
                    ndidStatus = 100;
                    break;
                case (NdidStatus.Errored):
                    ndidStatus = 400;
                    break;
                case (NdidStatus.Cancelled):
                    ndidStatus = 499;
                    break;
            }
            return ndidStatus;
        }

        private string GetStatusName(string status)
        {
            var ndidStatus = "";
            var convertStatus = Enum.Parse<NdidStatus>(status, true);
            switch (convertStatus)
            {
                case (NdidStatus.Pending):
                    ndidStatus = "Pending";
                    break;
                case (NdidStatus.Confirmed):
                    ndidStatus = "Pending";
                    break;
                case (NdidStatus.Completed):
                    ndidStatus = "Completed";
                    break;
                case (NdidStatus.Rejected):
                    ndidStatus = "Rejected";
                    break;
                case (NdidStatus.Complicated):
                    ndidStatus = "Pending";
                    break;
                case (NdidStatus.PartialCompleted):
                    ndidStatus = "Pending";
                    break;
                case (NdidStatus.Errored):
                    ndidStatus = "Errored";
                    break;
                case (NdidStatus.Cancelled):
                    ndidStatus = "Cancelled";
                    break;
            }
            return ndidStatus;
        }

        private string GetNdidStatus(string status)
        {
            var ndidStatus = "";
            var convertStatus = Enum.Parse<NdidStatus>(status, true);
            switch (convertStatus)
            {
                case (NdidStatus.Pending):
                    ndidStatus = "Pending";
                    break;
                case (NdidStatus.Confirmed):
                    ndidStatus = "Confirmed";
                    break;
                case (NdidStatus.Completed):
                    ndidStatus = "Completed";
                    break;
                case (NdidStatus.Rejected):
                    ndidStatus = "Rejected";
                    break;
                case (NdidStatus.Complicated):
                    ndidStatus = "Complicated";
                    break;
                case (NdidStatus.PartialCompleted):
                    ndidStatus = "PartialCompleted";
                    break;
                case (NdidStatus.Errored):
                    ndidStatus = "Errored";
                    break;
                case (NdidStatus.Cancelled):
                    ndidStatus = "Cancelled";
                    break;
            }
            return ndidStatus;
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

        private bool TryParseInquiryResponse(string resultString, out InquiryResponseContent responseContent)
        {
            try
            {
                responseContent = _jsonSerializer.Deserialize<InquiryResponseContent>(resultString);
                return responseContent != null;
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to deserialize inquiry response content. Exception: {Exception}, Result: {Result}", ex, resultString);
                responseContent = null;
                return false;
            }
        }

        private bool TryParseCloseResponse(string resultString, out CloseResponseContent responseContent)
        {
            try
            {
                responseContent = _jsonSerializer.Deserialize<CloseResponseContent>(resultString);
                return responseContent != null;
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to deserialize close response content. Exception: {Exception}, Result: {Result}", ex, resultString);
                responseContent = null;
                return false;
            }
        }

        private (string th, string en) GetErrorMessages(string errorCode)
        {
            var errorSection = _configuration.GetSection($"NdidRP:Errors:{errorCode}");
            var errorMessageTh = errorSection.GetValue<string>("ErrorMessageTH");
            var errorMessageEn = errorSection.GetValue<string>("ErrorMessageEN");

            return (errorMessageTh, errorMessageEn);
        }
    }

    public class InquiryResponseContent
    {
        public Header header { get; set; }
        public DataRequestList[] data_request_list { get; set; }
    }

    public class Header
    {
        public string request_tran_id { get; set; }
        public string response_tran_id { get; set; }
        public string response_datetime { get; set; }
        public string response_code { get; set; }
        public string response_desc { get; set; }
    }

    public class DataRequestList
    {
        public string source_node_id { get; set; }
        public string service_id { get; set; }
        public string data { get; set; }
    }

    public class CloseResponseContent
    {
        public Header header { get; set; }
    }
}
