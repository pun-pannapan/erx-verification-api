using System.Collections.Generic;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public abstract class NdidIdpsListResponse<T>
    {
        public List<T> ReadyToUseList { get; set; }
        public List<T> OnTheFlySupport { get; set; }
        public List<T> NoNdid { get; set; }
    }
}
