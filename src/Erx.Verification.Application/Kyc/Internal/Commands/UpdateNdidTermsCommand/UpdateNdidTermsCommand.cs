using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Queries.GetRpInquiryQuery;
using Erx.Verification.Application.Options;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidTermsCommand
{
    public class UpdateNdidTermsCommand : UpdateKycApplicationRequest, IRequest<UpdateNdidTermsCommandResult>
    {
        [JsonPropertyName("isAcceptTnC")]
        public bool IsAcceptedNdidTermsAndConditions { get; set; }

        [JsonPropertyName("isCancelRequest")]
        public bool? IsCancelNdid { get; set; }
        public bool IsUpgradeNdidTerms { get; set; }
    }

    internal class UpdateNdidTermsCommandHandler : IRequestHandler<UpdateNdidTermsCommand, UpdateNdidTermsCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IExchangeRepository<VerificationModel> _exchangeRepository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IOptions<NdidRPOptions> _ndidRpOptions;
        private readonly ILogger _logger;
        private readonly IJsonSerializer _jsonSerializer;

        public UpdateNdidTermsCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IExchangeRepository<VerificationModel> exchangeRepository,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider,
            IOptions<NdidRPOptions> ndidRpOptions,
            ILogger logger,
            IJsonSerializer jsonSerializer)
        {
            _kycRepository = kycRepository;
            _investorV2Repository = investorV2Repository;
            _exchangeRepository = exchangeRepository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
            _ndidRpOptions = ndidRpOptions;
            _logger = logger;
            _jsonSerializer = jsonSerializer;
        }

        public async Task<UpdateNdidTermsCommandResult> Handle(UpdateNdidTermsCommand request, CancellationToken cancellationToken)
        {
            var application = await _kycRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            if (application == null)
            {
                throw new NullReferenceException("Application Not Found");
            }

            var identityThirdParty = new IdentityThirdParty
            {
                Ndid = new Ndid
                {
                    Status = NdidStatusCode.Request,
                    StatusNameDisplay = NdidStatusDisplayName.Request,
                    StatusName = nameof(NdidStatus.Pending),
                    StatusNdid = nameof(NdidStatus.Pending),
                    AcceptedNdidTermsAndConditionDateTime = _dateTimeProvider.UtcNow
                }
            };

            application.IdentityThirdParty = identityThirdParty;
            application.IdentityThirdParty.Ndid.IsAcceptedNdidTermsAndConditions = request.IsAcceptedNdidTermsAndConditions;
            if (request.IsCancelNdid == true)
            {
                // Prepare the request body for closing the NDID request
                var requestTransId = GetTransId();
                var requestDatetime = _dateTimeProvider.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
                var identifier = "";
                var reference_id = "";
                var request_id = "";
                var ticks = _dateTimeProvider.ThaiTime.Ticks.ToString();
                if (request.IsUpgradeNdidTerms)
                {
                    identifier = application.NationalIdCard?.IdCardNumber?.Replace(" ", "");
                    reference_id = $"ERX{ticks}";
                    request_id = "citizen_id";
                }
                else
                {
                    identifier = application.IdentityThirdParty.Ndid.Identifier;
                    reference_id = application.IdentityThirdParty.Ndid.ReferenceId;
                    request_id = application.IdentityThirdParty.Ndid.RequestId;
                }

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
                    identifier = identifier,
                    reference_id = reference_id,
                    request_id = request_id,
                };

                var body = _jsonSerializer.Serialize(obj);
                var result = await _mediator.Send(new GetRpInquiryQuery
                {
                    Body = body,
                    EndPoint = "v1/ndidrp/close/request"
                }, cancellationToken);

                //Call RP to close ticket
                //Fire and forget
                var rp_response = !TryParseCloseResponse(result.ToString(), out var responseContent);
                if (result == null || rp_response)
                {
                    _logger.Error("Failed to call NDID RP close request endpoint. Result: {Result}", result);
                }
                if (responseContent.header == null || responseContent.header?.response_code != "0000")
                {
                    var errorCode = responseContent.header?.response_code ?? "Null response header code";
                    var errorDesc = responseContent.header?.response_desc ?? "Null response header description";
                    _logger.Error("NDID RP close request failed. Response code: {ResponseCode}, Description: {ResponseDesc}",
                        errorCode, errorDesc);
                }
            }

            try
            {
                _logger.Information("UpgradeNdidTerms Request info" + _jsonSerializer.Serialize(request));
                if (request.IsUpgradeNdidTerms)
                {
                    application.State = KycState.UpgradeNdidSelectIdps;
                    var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == application.OktaId))).FirstOrDefault();
                    if (investorV2 == null)
                    {
                        throw new NullReferenceException("InvestorV2 Not Found");
                    }
                    var verificationModel = (await _exchangeRepository.QueryDefinitionAsync(i => i.Where(c => c.InvestorId == investorV2.Id))).FirstOrDefault();
                    if (verificationModel != null)
                    {
                        verificationModel.Channel = VerificationChannel.NDID;
                        verificationModel.Status = VerificationStatus.Incomplete;
                        verificationModel.RejectReason = string.Empty;
                        verificationModel.LastUpdateDateTime = _dateTimeProvider.UtcNow;
                        await _exchangeRepository.UpdateEntityAsync(verificationModel);
                    }
                    else
                    {
                        var id = Guid.NewGuid().ToString("N");
                        verificationModel = new VerificationModel
                        {
                            Id = id,
                            Channel = VerificationChannel.NDID,
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            InvestorId = investorV2.Id,
                            Status = VerificationStatus.Incomplete,
                            Token = Guid.NewGuid().ToString("N"),
                            Documents = new List<object>
                {
                    new Document
                    {
                        CreateDateTime = _dateTimeProvider.UtcNow,
                        FileUrl =null,
                        Type = null
                    }
                }
                        };
                        await _exchangeRepository.CreateEntityAsync(verificationModel);
                    }
                }
                else
                {
                    application.State = KycState.NdidSelectIdps;
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to Upgrade NdidTerms. Exception: {Exception}", ex);
                throw;
            }

            try
            {
                await UpdateThirdPartyInvestorV2(application.OktaId, identityThirdParty);
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to update third-party investor V2. Exception: {Exception}", ex);
                throw;
            }

            try
            {
                await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
                {
                    Application = application,
                    NextState = request.NextState
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to update KYC application. Exception: {Exception}", ex);
                throw;
            }

            return new UpdateNdidTermsCommandResult();
        }

        private async Task UpdateThirdPartyInvestorV2(string oktaId, IdentityThirdParty identityThirdParty)
        {
            var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == oktaId))).FirstOrDefault();

            if (investorV2 != null)
            {
                investorV2.IdentityThirdParty = identityThirdParty;
                await _investorV2Repository.UpdateEntityAsync(investorV2);
            }
            else
            {
                _logger.Information("UpdateNdidTermsCommand, donot find information in investorV2 oktaId:{oktaId}", oktaId);
            }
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

        private bool TryParseCloseResponse(string resultString, out CloseResponseContent responseContent)
        {
            try
            {
                responseContent = _jsonSerializer.Deserialize<CloseResponseContent>(resultString);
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

    public class CloseResponseContent
    {
        public Header header { get; set; }
    }

    public class Header
    {
        public string request_tran_id { get; set; }
        public string response_tran_id { get; set; }
        public string response_datetime { get; set; }
        public string response_code { get; set; }
        public string response_desc { get; set; }
    }

}
