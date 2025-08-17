using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using ERX.Axis.Data;
using System;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestsQuery
{
    public class GetKycApplicationChangeRequestsQueryResult : PagingResponse<KycApplicationChangeRequestData>
    {
    }

    public class KycApplicationChangeRequestData
    {
        public string Id { get; set; }
        public string FirstNameEnglish { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string LastNameEnglish { get; set; }
        public CustomerType CustomerType { get; set; }
        public string EmailAddress { get; set; }
        public ChangeRequestStatus Status { get; set; }
        public string RejectReason { get; set; }
        public string RequestedBy { get; set; }
        public string UpdatedStatusBy { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime LastUpdatedDateTime { get; set; }
    }
}
