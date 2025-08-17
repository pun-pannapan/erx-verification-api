using System;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Enums;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationExportExcelRejectAndPendingQuery
{
    public class GetKycApplicationExportExcelRejectAndPendingQueryResult
    {
        public byte[] Data { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
    }

    [ExcelExportAttribute("KycApplication")]
    public class GetKycApplicationExportExcelRejectAndPendingQueryExcel : IExcelExport
    {
        [ExcelExportColumn(Ordinal = 1)]
        public string InvestorId { get; set; }
        [ExcelExportColumn(Ordinal = 2)]
        public string OktaId { get; set; }
        [ExcelExportColumn(Ordinal = 3)]
        public bool IsXdInvestor { get; set; }
        [ExcelExportColumn(Ordinal = 4)]
        public KycState State { get; set; }
        [ExcelExportColumn(ColumnName = "SubmittedDate", Ordinal = 5)]
        public DateTime? SubmittedDateTime { get; set; }
        [ExcelExportColumn(Ordinal = 6)]
        public string TitleNameEnglish { get; set; }
        [ExcelExportColumn(Ordinal = 7)]
        public string TitleNameThai { get; set; }
        [ExcelExportColumn(Ordinal = 8)]
        public string FirstNameEnglish { get; set; }
        [ExcelExportColumn(Ordinal = 9)]
        public string LastNameEnglish { get; set; }
        [ExcelExportColumn(Ordinal = 10)]
        public string FirstNameThai { get; set; }
        [ExcelExportColumn(Ordinal = 11)]
        public string LastNameThai { get; set; }
        [ExcelExportColumn(Ordinal = 12)]
        public string MiddleNameEnglish { get; set; }
        [ExcelExportColumn(Ordinal = 13)]
        public string MiddleNameThai { get; set; }
        [ExcelExportColumn(Ordinal = 14)]
        public string EmailAddress { get; set; }
        [ExcelExportColumn(Ordinal = 15)]
        public string RejectReason { get; set; }
        [ExcelExportColumn(Ordinal = 16)]
        public string CustomerType { get; set; }
        [ExcelExportColumn(Ordinal = 17)]
        public DateTime RegisteredDateTime { get; set; }
        [ExcelExportColumn(Ordinal = 18)]
        public DateTime LastUpdateDateTime { get; set; }
        [ExcelExportColumn(Ordinal = 19)]
        public int? RiskLevel { get; set; }
        [ExcelExportColumn(Ordinal = 20)]
        public string Risk3Reason { get; set; }
    }
}
