using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationExportExcelQuery
{
    public class GetKycApplicationExportExcelQuery : AzureAdHttpContextRequest, IRequest<GetKycApplicationExportExcelQueryResult>
    {
        public int? Page { get; set; }
        public int? PageSize { get; set; }
        public bool IsRiskLevel3 { get; set; }
        public bool IsRejected { get; set; }
        public string ApplicationId { get; set; }
        public string OktaId { get; set; }
        public string KycState { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string FirstNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameEnglish { get; set; }
        public string LastNameThai { get; set; }
        public string CustomerType { get; set; }
        public string EmailAddress { get; set; }
        public bool? IsXdInvestor { get; set; }
        public bool? IsFatcaCompleted { get; set; }
        public bool IsPendingApprove { get; set; }
        public bool IsPendingApplication { get; set; }
        public string AccreditedInvestorType { get; set; }
        public string AccreditedInvestorStatus { get; set; }
        public string RejectReason { get; set; }
        public string RegisteredDateTime { get; set; }
        public string LastUpdateDateTime { get; set; }
        public string SubmittedDateTime { get; set; }
        public string ComplyAdvantageVerification { get; set; }
        public string LedVerification { get; set; }
        public string DopaVerification { get; set; }
        public string MatiVerification { get; set; }
        public string NfcVerification { get; set; }
        public string RiskLevel3 { get; set; }
        public int? RiskLevel { get; set; }
        public string SortColumn { get; set; } = "registeredDateTime";
        public string SortBy { get; set; } = "ASC";
        public KycExportTemplateType ExportTemplateType { get; set; }
    }

    internal class GetKycApplicationExportExcelQueryHandler : IRequestHandler<GetKycApplicationExportExcelQuery, GetKycApplicationExportExcelQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExcelService _excelService;
        private readonly IMediator _mediator;

        public GetKycApplicationExportExcelQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IDateTimeProvider dateTimeProvider,
            IExcelService excelService,
            IMediator mediator)
        {
            _mediator = mediator;
            _repository = repository;
            _excelService = excelService;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetKycApplicationExportExcelQueryResult> Handle(GetKycApplicationExportExcelQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycApplicationsQuery.GetKycApplicationsQuery
            {
                PageSize = request.PageSize,
                Page = request.Page,
                ApplicationId = request.ApplicationId,
                OktaId = request.OktaId,
                KycState = request.KycState,
                CustomerCode = request.CustomerCode,
                CustomerName = request.CustomerName,
                FirstNameEnglish = request.FirstNameEnglish,
                FirstNameThai = request.FirstNameThai,
                MiddleNameEnglish = request.MiddleNameEnglish,
                MiddleNameThai = request.MiddleNameThai,
                LastNameEnglish = request.LastNameEnglish,
                LastNameThai = request.LastNameThai,
                CustomerType = request.CustomerType,
                EmailAddress = request.EmailAddress,
                IsXdInvestor = request.IsXdInvestor,
                IsFatcaCompleted = request.IsFatcaCompleted,
                AccreditedInvestorType = request.AccreditedInvestorType,
                AccreditedInvestorStatus = request.AccreditedInvestorStatus,
                RejectReason = request.RejectReason,
                RegisteredDateTime = request.RegisteredDateTime,
                LastUpdateDateTime = request.LastUpdateDateTime,
                SubmittedDateTime = request.SubmittedDateTime,
                ComplyAdvantageVerification = request.ComplyAdvantageVerification,
                LedVerification = request.LedVerification,
                DopaVerification = request.DopaVerification,
                MatiVerification = request.MatiVerification,
                NfcVerification = request.NfcVerification,
                RiskLevel3 = request.RiskLevel3,
                RiskLevel = request.RiskLevel,
                IsPendingApplication = request.IsPendingApplication,
                IsPendingApprove = request.IsPendingApprove,
                IsRejected = request.IsRejected,
                IsRiskLevel3 = request.IsRiskLevel3,
                Name = request.Name,
                SortBy = request.SortBy,
                SortColumn = request.SortColumn
            }, cancellationToken);

            var kycMapper = result.Applications.Select(x => new GetKycApplicationExportExcelQueryExcel()
            {
                InvestorId = x.InvestorId,
                OktaId = x.OktaId,
                TitleNameThai = x.TitleNameThai,
                TitleNameEnglish = x.TitleNameEnglish,
                FirstNameThai = x.FirstNameThai,
                LastNameThai = x.LastNameThai,
                FirstNameEnglish = x.FirstNameEnglish,
                LastNameEnglish = x.LastNameEnglish,
                MiddleNameThai = x.MiddleNameThai,
                MiddleNameEnglish = x.MiddleNameEnglish,
                EmailAddress = x.EmailAddress,
                IsXdInvestor = x.IsXdInvestor,
                Fatca = x.IsFatcaCompleted,
                State = x.State,
                CAStatus = x.ComplyAdvantage?.Status,
                DopaStatus = x.Dopa?.Status,
                MatiStatus = x.Mati?.Status,
                LedStatus = x.Led?.Status,
                NfcNonNfcStatus = x.NewForeignerRegister?.DocumentVerificationStatus,
                CustomerType = x.CustomerType,
                RegisteredDateTime = x.RegisteredDateTime,
                LastUpdateDateTime = x.LastUpdateDateTime,
                RejectReason = x.RejectReason,
                SubmittedDateTime = x.SubmittedDateTime,
                AccreditedInvestorStatus = x.AccreditedInvestorStatus,
                AccreditedInvestorType = x.AccreditedInvestorType,
                RiskLevel = x.RiskLevel,
                Risk3Reason = x.RiskLevel3?.Reasons != null ? string.Join(", ", x.RiskLevel3?.Reasons?.Select(x => x.Message).ToArray()) : string.Empty
            }).ToList();

            var exportBytes = await _excelService.ExportExcelWithAttribute(kycMapper);

            var dateCurrent = DateTime.Now.ToString("yyyy-MM-dd", new CultureInfo("en-US"));

            return new GetKycApplicationExportExcelQueryResult
            {
                Data = exportBytes,
                FileName = $"ExportKycApplication_{dateCurrent}.xlsx",
                MimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            };
        }
    }
}
