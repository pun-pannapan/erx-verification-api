using Erx.Verification.Application.IdentityVerifications.ResendMatiCommand;
using Erx.Verification.Application.IdentityVerifications.ResetMatiCommand;
using Erx.Verification.Application.IdentityVerifications.UpdateComplyAdvantageCommand;
using Erx.Verification.Application.IdentityVerifications.UpdateDopaStatusCommand;
using Erx.Verification.Application.IdentityVerifications.UpdateLedStatusCommand;
using Erx.Verification.Application.IdentityVerifications.UpdateNdidStatusCommand;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.SendEmailListToInvestorWithAuthenCommand;
using Erx.Verification.Application.Kyc.Internal.Queries.GetActiveInvestorEmailQuery;
using Erx.Verification.Application.Kyc.Internal.Queries.GetInvestorEmailListQuery;
using Erx.Verification.Application.KycOps.Commands.ApproveRiskLevel3Command;
using Erx.Verification.Application.KycOps.Commands.CloseAccountCommand;
using Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand;
using Erx.Verification.Application.KycOps.Commands.RejectKycApplicationCommand;
using Erx.Verification.Application.KycOps.Commands.UpdateKycApplicationChangeRequestStatusCommand;
using Erx.Verification.Application.KycOps.Commands.UpdatePassportDuplicateCommand;
using Erx.Verification.Application.KycOps.Commands.UpdateReKycDuplicateCommand;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestByIdQuery;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestsQuery;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationExportExcelQuery;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationExportExcelRejectAndPendingQuery;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationsQuery;
using Erx.Verification.Application.KycOps.Queries.GetPassportValidateByIdQuery;
using Erx.Verification.Application.KycOps.Queries.GetPassportValidateListQuery;
using Erx.Verification.Application.KycOps.Queries.GetResetMatiQuery;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class KycOpsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IBackgroundQueueService<IdentityCheckModel> _channel;
        private readonly IBackgroundQueueService<SendEmailToAllInvestorModel> _channelSendEmailToAllInvestor;
        private readonly IBackgroundQueueService<SendEmailListToInvestorModel> _channelSendEmailListToInvestor;
        private readonly IHttpContextAccessor _httpContext;

        public KycOpsController(IMediator mediator,
            IBackgroundQueueService<IdentityCheckModel> channel,
            IBackgroundQueueService<SendEmailToAllInvestorModel> channelSendEmailToAllInvestor,
            IBackgroundQueueService<SendEmailListToInvestorModel> channelSendEmailListToInvestor,
            IHttpContextAccessor httpContext)
        {
            _mediator = mediator;
            _channel = channel;
            _channelSendEmailToAllInvestor = channelSendEmailToAllInvestor;
            _channelSendEmailListToInvestor = channelSendEmailListToInvestor;
            _httpContext = httpContext;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("")]
        //[ProducesResponseType(typeof(GetKycApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetAllApplicationsAsync(
            [FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromQuery] bool? testField,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                testField = testField
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("Export")]
        public async Task<FileContentResult> GetAllExportExcelApplicationsAsync(
            [FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationExportExcelQuery
            {
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                ExportTemplateType = Domain.Enums.KycExportTemplateType.AllPending
            }, cancellationToken);
            return File(result.Data, result.MimeType, result.FileName);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}")]
        //[ProducesResponseType(typeof(GetKycApplicationByIdQueryResult), 200)]
        public async Task<IActionResult> GetApplicationByIdAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationByIdQuery
            {
                Id = id
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("RiskLevel3")]
        //[ProducesResponseType(typeof(GetKycApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetRiskLevel3ApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                IsRiskLevel3 = true,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ExportRiskLevel3")]
        public async Task<FileContentResult> GetExportExcelRiskLevel3ApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            [FromQuery] bool? isFatcaCompleted,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationExportExcelRejectAndPendingQuery
            {
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                IsRiskLevel3 = true,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                ExportTemplateType = Domain.Enums.KycExportTemplateType.PendingRisk3AndRejected
            }, cancellationToken);
            return File(result.Data, result.MimeType, result.FileName);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("Rejected")]
        //[ProducesResponseType(typeof(GetKycApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetRejectedApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                IsRejected = true
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ExportRejected")]
        public async Task<FileContentResult> GetExportExcelRejectedApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationExportExcelRejectAndPendingQuery
            {
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                IsRejected = true,
                ExportTemplateType = Domain.Enums.KycExportTemplateType.PendingRisk3AndRejected
            }, cancellationToken);
            return File(result.Data, result.MimeType, result.FileName);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("Pending")]
        //[ProducesResponseType(typeof(GetKycApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetPendingApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromQuery] bool? testField,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                IsPendingApplication = true,
                testField = testField
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ExportPending")]
        public async Task<FileContentResult> GetExportExcelPendingApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationExportExcelQuery
            {
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                IsPendingApplication = true,
                ExportTemplateType = Domain.Enums.KycExportTemplateType.AllPending
            }, cancellationToken);
            return File(result.Data, result.MimeType, result.FileName);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("PendingApprove")]
        //[ProducesResponseType(typeof(GetKycApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetPendingApproveApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromQuery] int? ndidStatus,
            [FromQuery] bool? testField,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                IsPendingApprove = true,
                NdidStatus = ndidStatus,
                testField = testField
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ExportPendingApprove")]
        public async Task<FileContentResult> GetExportExcelPendingApproveApplicationsAsync([FromQuery] string applicationId,
            [FromQuery] string oktaId,
            [FromQuery] string kycState,
            [FromQuery] string customerCode,
            [FromQuery] string customerName,
            [FromQuery] string firstNameEnglish,
            [FromQuery] string firstNameThai,
            [FromQuery] string middleNameEnglish,
            [FromQuery] string middleNameThai,
            [FromQuery] string lastNameEnglish,
            [FromQuery] string lastNameThai,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] bool? isXdInvestor,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string accreditedInvestorType,
            [FromQuery] string accreditedInvestorStatus,
            [FromQuery] string rejectReason,
            [FromQuery] string registeredDateTime,
            [FromQuery] string lastUpdateDateTime,
            [FromQuery] string submittedDateTime,
            [FromQuery] string complyAdvantage,
            [FromQuery] string led,
            [FromQuery] string dopa,
            [FromQuery] string mati,
            [FromQuery] string nfc,
            [FromQuery] string riskLevel3,
            [FromQuery] int? riskLevel,
            [FromQuery] string sort,
            [FromQuery] string order,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationExportExcelQuery
            {
                PageSize = pageSize,
                Page = page,
                ApplicationId = applicationId,
                OktaId = oktaId,
                KycState = kycState,
                CustomerCode = customerCode,
                CustomerName = customerName,
                FirstNameEnglish = firstNameEnglish,
                FirstNameThai = firstNameThai,
                MiddleNameEnglish = middleNameEnglish,
                MiddleNameThai = middleNameThai,
                LastNameEnglish = lastNameEnglish,
                LastNameThai = lastNameThai,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                IsXdInvestor = isXdInvestor,
                IsFatcaCompleted = isFatcaCompleted,
                AccreditedInvestorType = accreditedInvestorType,
                AccreditedInvestorStatus = accreditedInvestorStatus,
                RejectReason = rejectReason,
                RegisteredDateTime = registeredDateTime,
                LastUpdateDateTime = lastUpdateDateTime,
                SubmittedDateTime = submittedDateTime,
                ComplyAdvantageVerification = complyAdvantage,
                LedVerification = led,
                DopaVerification = dopa,
                MatiVerification = mati,
                NfcVerification = nfc,
                RiskLevel3 = riskLevel3,
                RiskLevel = riskLevel,
                SortBy = order,
                SortColumn = sort,
                IsPendingApprove = true,
                ExportTemplateType = Domain.Enums.KycExportTemplateType.AllPending
            }, cancellationToken);
            return File(result.Data, result.MimeType, result.FileName);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ChangeRequest")]
        [ProducesResponseType(typeof(CreateKycApplicationChangeRequestCommandResult), 200)]
        public async Task<IActionResult> CreateApplicationChangeRequestAsync([FromBody] CreateKycApplicationChangeRequestCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ChangeRequest")]
        [ProducesResponseType(typeof(GetKycApplicationChangeRequestsQueryResult), 200)]
        public async Task<IActionResult> GetApplicationChangeRequestsAsync([FromQuery] int page, [FromQuery] int pageSize, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationChangeRequestsQuery
            {
                PageSize = pageSize,
                Page = page
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ChangeRequest/{id}")]
        //[ProducesResponseType(typeof(GetKycApplicationChangeRequestByIdQueryResult), 200)]
        public async Task<IActionResult> GetApplicationChangeRequestByIdAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationChangeRequestByIdQuery
            {
                Id = id
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/ResetMati")]
        public async Task<IActionResult> ResetMatiAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetResetMatiQuery
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok(result);
        }

        [HttpPatch]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ChangeRequest")]
        [ProducesResponseType(typeof(UpdateKycApplicationChangeRequestStatusCommandResult), 200)]
        public async Task<IActionResult> UpdateApplicationChangeRequestAsync([FromBody] UpdateKycApplicationChangeRequestStatusCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/Complete")]
        public async Task<IActionResult> CompletedAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            await _channel.EnqueueAsync(new IdentityCheckModel
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("Reject")]
        public async Task<IActionResult> RejectAsync([FromBody] RejectKycApplicationCommand request, CancellationToken cancellationToken)
        {
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("ApproveRiskLevel")]
        public async Task<IActionResult> ApproveRiskLevelAsync([FromBody] ApproveRiskLevel3Command request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/Dopa")]
        public async Task<IActionResult> DopaAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateDopaStatusCommand
            {
                ApplicationId = id,
                IsForceRecheck = true
            }, cancellationToken);

            await _channel.EnqueueAsync(new IdentityCheckModel
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/Led")]
        public async Task<IActionResult> LedAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateLedStatusCommand
            {
                ApplicationId = id,
                IsForceRecheck = true
            }, cancellationToken);

            await _channel.EnqueueAsync(new IdentityCheckModel
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/ComplyAdvantage")]
        public async Task<IActionResult> ComplyAdvantageAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateComplyAdvantageCommand
            {
                ApplicationId = id,
                IsForceRecheck = true
            }, cancellationToken);

            await _channel.EnqueueAsync(new IdentityCheckModel
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/Mati")]
        public async Task<IActionResult> MatiAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ResendMatiCommand
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/ResetMati")]
        public async Task<IActionResult> ResetMatiAsync([FromRoute] string id, [FromForm] ResetMatiFileContent request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ResetMatiCommand
            {
                ApplicationId = id,
                FileUpload = request
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/CloseAccount")]
        public async Task<IActionResult> CloseAccountAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CloseAccountCommand
            {
                InvestorId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("SendEmailToAllInvestor")]
        public async Task<IActionResult> SendEmailToAllInvestorAsync([FromBody] SendEmailToAllInvestorRequest request, [FromQuery] bool? confirm, CancellationToken cancellationToken)
        {

            if (confirm.HasValue && confirm.Value)
            {
                request.Name = _httpContext?.HttpContext?.User?.Claims.FirstOrDefault(e => e.Type == "name")?.Value ?? "LOCAL";
                await _channelSendEmailToAllInvestor.EnqueueAsync(new SendEmailToAllInvestorModel
                {
                    Content = request.Content,
                    Subject = request.Subject,
                    Name = request.Name
                }, cancellationToken);
                return Ok();
            }

            var result = await _mediator.Send(new GetActiveInvestorEmailQuery(), cancellationToken);

            return Ok(new
            {
                Count = result.Count
            });
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("SendEmailListToInvestor")]
        public async Task<IActionResult> SendEmailListToInvestorCommandAsync([FromBody] SendEmailListToInvestorWithAuthenCommand request, [FromQuery] bool? confirm, CancellationToken cancellationToken)
        {

            if (confirm.HasValue && confirm.Value)
            {
                request.Name = _httpContext?.HttpContext?.User?.Claims.FirstOrDefault(e => e.Type == "name")?.Value ?? "LOCAL";
                await _channelSendEmailListToInvestor.EnqueueAsync(new SendEmailListToInvestorModel
                {
                    Content = request.Content,
                    Subject = request.Subject,
                    EmailList = request.EmailList,
                    Name = request.Name
                }, cancellationToken);
                return Ok();
            }

            var result = await _mediator.Send(new GetInvestorEmailListQuery
            {
                Emails = request.EmailList
            }, cancellationToken);

            return Ok(new
            {
                Count = result.Count
            });
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/Ndid")]
        public async Task<IActionResult> NdidAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateNdidStatusCommand
            {
                ApplicationId = id
            }, cancellationToken);

            await _channel.EnqueueAsync(new IdentityCheckModel
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("updateInvestorV2")]
        public async Task<IActionResult> UpdateInvestorV2Async([FromBody] UpdateInvestorCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/passportValidateList")]
        public async Task<IActionResult> GetPassportValidateListAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetPassportValidateListQuery()
            {
                Id = id
            }, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/updatePassportDuplicate")]
        public async Task<IActionResult> UpdatePassportDuplicateAsync([FromRoute] string id, [FromBody] UpdatePassportDuplicateCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            var result = await _mediator.Send(request, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/passportValidateDetail")]
        public async Task<IActionResult> GetPassportValidateDetailAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetPassportValidateByIdQuery()
            {
                Id = id
            }, cancellationToken);
            return Ok(result);
        }
    }
}
