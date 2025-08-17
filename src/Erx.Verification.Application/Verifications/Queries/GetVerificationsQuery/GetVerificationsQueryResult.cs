using Erx.Verification.Domain.Enums;
using System;

namespace Erx.Verification.Application.Verifications.Queries.GetVerificationsQuery
{
    public class GetVerificationsQueryResult
    {
        public string Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime SubmittedDateTime { get; set; }
        public DateTime? VerifiedDateTime { get; set; }
        public string Nationality { get; set; }
        public VerificationChannel Channel { get; set; }
        public VerificationStatus Status { get; set; }
        public string VerifiedBy { get; set; }
        public string RejectReason { get; set; }
        public string UploadedBy { get; set; }
        public DateTime UploadedDateTime { get; set; }
    }
}
