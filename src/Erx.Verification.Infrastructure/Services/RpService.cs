using DocumentFormat.OpenXml.Vml;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Webhook.Commands.RPRequestCommand;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Rp;
using System;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class RpService : IRpService
    {
        private const string _createRequestResult = "create_request_result";
        private const string _requestStatus = "request_status";
        private const string _closeRequestResult = "close_request_result";
        private const string _error = "error";

        private readonly IJsonSerializer _jsonSerializer;
        private readonly IDateTimeProvider _dateTimeProvider;

        public RpService(IJsonSerializer jsonSerializer, IDateTimeProvider dateTimeProvider)
        {
            _jsonSerializer = jsonSerializer;
            _dateTimeProvider = dateTimeProvider;
        }
        public bool IsValidRequest(string data)
        {
            _jsonSerializer.TryDeserialize<RpCallbackRequest>(data, out var reRequest);
            var validateRequest = ValidateRequest(reRequest);
            if (validateRequest.StatusCode != RpStatusCode.Success)
                return false;

            return true;
        }

        public Task<RpRequestCommandResult> GetSuccessResult(string data)
        {
            _jsonSerializer.TryDeserialize<RpCallbackRequest>(data, out var reRequest);
            var partnerTransactionUserId = reRequest.PartnerTxnUid;
            var partnerId = reRequest.PartnerId;

            var header = new RPRequestCommandResultHeader()
            {
                PartnerTransactionUserId = partnerTransactionUserId,
                PartnerId = partnerId,
                StatusCode = RpStatusCode.Success,
                ErrorCode = string.Empty,
                ErrorDesc = string.Empty,
                ResponseDt = _dateTimeProvider.ThaiTime.ToString("yyyy-MM-ddTHH:mm:ss+07:00")
            };

            var rpRequestCommandResult = new RpRequestCommandResult()
            {
                Header = header
            };

            return Task.FromResult<RpRequestCommandResult>(rpRequestCommandResult);
        }

        public Task<RpRequestCommandResult> GetFailResult(string data)
        {
            _jsonSerializer.TryDeserialize<RpCallbackRequest>(data, out var reRequest);
            var partnerTransactionUserId = reRequest.PartnerTxnUid;
            var partnerId = reRequest.PartnerId;
            var validateRequest = ValidateRequest(reRequest);

            var header = new RPRequestCommandResultHeader()
            {
                PartnerTransactionUserId = partnerTransactionUserId,
                PartnerId = partnerId,
                StatusCode = validateRequest.StatusCode,
                ErrorCode = validateRequest.ErrorCode,
                ErrorDesc = validateRequest.ErrorDesc,
                ResponseDt = _dateTimeProvider.ThaiTime.ToString("yyyy-MM-ddTHH:mm:ss+07:00")
            };

            var rpRequestCommandResult = new RpRequestCommandResult()
            {
                Header = header
            };

            return Task.FromResult<RpRequestCommandResult>(rpRequestCommandResult);
        }

        private RPRequestCommandResultHeader ValidateRequest(RpCallbackRequest rpRequest)
        {
            //Check forbiden for authentication
            //No need for implement at this period

            //Check bad request
            var rpRequestCommandResultHeader = new RPRequestCommandResultHeader();
            rpRequestCommandResultHeader.ErrorCode = RpErrorCode.InvalidMandatoryField;
            rpRequestCommandResultHeader.ErrorDesc = RpErrorDescription.InvalidMandatoryField;
            rpRequestCommandResultHeader.StatusCode = RpStatusCode.BadRequest;

            var requestId = rpRequest.RequestId;
            var requestType = rpRequest.Type;

            if (string.IsNullOrWhiteSpace(requestId) || string.IsNullOrWhiteSpace(requestType))
            {
                return rpRequestCommandResultHeader;
            }
            else if (requestType == _createRequestResult)
            {
                if (rpRequest == null)
                    return rpRequestCommandResultHeader;

                if (string.IsNullOrWhiteSpace(rpRequest.PartnerTxnUid) || string.IsNullOrWhiteSpace(rpRequest.PartnerId)
                    || (rpRequest.RequestDt == null) || string.IsNullOrWhiteSpace(rpRequest.PartnerNodeId)
                    || string.IsNullOrWhiteSpace(rpRequest.Type) || string.IsNullOrWhiteSpace(rpRequest.ReferenceId)
                    || string.IsNullOrWhiteSpace(rpRequest.RequestId) || (rpRequest.Success == null)
                    || string.IsNullOrWhiteSpace(rpRequest.CreationBlockHeight))
                    return rpRequestCommandResultHeader;
            }
            else if (requestType == _requestStatus)
            {
                if (string.IsNullOrWhiteSpace(rpRequest.PartnerTxnUid) 
                    || string.IsNullOrWhiteSpace(rpRequest.PartnerId)
                    || (rpRequest.RequestDt == null) 
                    || string.IsNullOrWhiteSpace(rpRequest.PartnerNodeId)
                    || string.IsNullOrWhiteSpace(rpRequest.Type) 
                    || string.IsNullOrWhiteSpace(rpRequest.ReferenceId)
                    || string.IsNullOrWhiteSpace(rpRequest.RequestId) 
                    || (rpRequest.Mode == null)
                    || string.IsNullOrWhiteSpace(rpRequest.RequestMessageHash) 
                    || (rpRequest.MinIal == null)
                    || (rpRequest.MinAal == null) 
                    || (rpRequest.MinIdp == null) 
                    || (rpRequest.IdpIdList == null)
                    || (rpRequest.DataRequestList == null) 
                    || (rpRequest.RequestTimeout == null)
                    || string.IsNullOrWhiteSpace(rpRequest.Status) 
                    || (rpRequest.Closed == null)
                    || (rpRequest.TimedOut == null) 
                    || string.IsNullOrWhiteSpace(rpRequest.BlockHeight)
                    )
                    return rpRequestCommandResultHeader;

                foreach (var idpIdItem in rpRequest.IdpIdList)
                {
                    if (idpIdItem == null || string.IsNullOrWhiteSpace(idpIdItem))
                    {
                        return rpRequestCommandResultHeader;
                    }
                }

                foreach (var datarequestItem in rpRequest.DataRequestList)
                {
                    if (datarequestItem == null 
                        || string.IsNullOrWhiteSpace(datarequestItem.ServiceId) 
                        || string.IsNullOrWhiteSpace(datarequestItem.RequestParamsHash)
                        //|| datarequestItem.ResponseList == null 
                        //|| datarequestItem.ResponseList.Count == 0
                        || datarequestItem.AsIdList == null 
                        || datarequestItem.AsIdList.Count == 0
                        || datarequestItem.MinAs == null
                        )
                    {
                        return rpRequestCommandResultHeader;
                    }

                    foreach (var asIdItem in datarequestItem.AsIdList)
                    {
                        if (string.IsNullOrWhiteSpace(asIdItem))
                        {
                            return rpRequestCommandResultHeader;
                        }
                    }
                    /*
                    foreach (var responseItem in datarequestItem.ResponseList)
                    {
                        if (responseItem == null || string.IsNullOrWhiteSpace(responseItem.AsId))
                        {
                            return rpRequestCommandResultHeader;
                        }
                    }
                    */
                }

                var isValidNdidStatus = Enum.TryParse(rpRequest.Status, true, out NdidStatus ndidStatus) && Enum.IsDefined(typeof(NdidStatus), ndidStatus);
                if (!isValidNdidStatus)
                {
                    return rpRequestCommandResultHeader;
                }
            }
            else if (requestType == _closeRequestResult)
            {
                if (rpRequest == null)
                    return rpRequestCommandResultHeader;

                if (string.IsNullOrWhiteSpace(rpRequest.PartnerTxnUid) || string.IsNullOrWhiteSpace(rpRequest.PartnerId)
                    || (rpRequest.RequestDt == null) || string.IsNullOrWhiteSpace(rpRequest.PartnerNodeId)
                    || string.IsNullOrWhiteSpace(rpRequest.Type) || string.IsNullOrWhiteSpace(rpRequest.ReferenceId)
                    || string.IsNullOrWhiteSpace(rpRequest.RequestId) || (rpRequest.Success == null))
                    return rpRequestCommandResultHeader;
            }
            else if (requestType == _error)
            {
                if (rpRequest == null)
                    return rpRequestCommandResultHeader;

                if (string.IsNullOrWhiteSpace(rpRequest.PartnerTxnUid) || string.IsNullOrWhiteSpace(rpRequest.PartnerId)
                    || (rpRequest.RequestDt == null) || string.IsNullOrWhiteSpace(rpRequest.PartnerNodeId)
                    || (rpRequest.Error == null) || string.IsNullOrWhiteSpace(rpRequest.Error.Message)
                    || rpRequest.Error.Code == null)
                    return rpRequestCommandResultHeader;
            }
            else
            {
                rpRequestCommandResultHeader.ErrorCode = RpErrorCode.DataIsnotWellFormed;
                rpRequestCommandResultHeader.ErrorDesc = RpErrorDescription.DataIsnotWellFormed;
                return rpRequestCommandResultHeader;
            }

            //Success case
            rpRequestCommandResultHeader.StatusCode = RpStatusCode.Success;
            rpRequestCommandResultHeader.ErrorCode = default(string);
            rpRequestCommandResultHeader.ErrorDesc = default(string);
            return rpRequestCommandResultHeader;
        }
    }
}
