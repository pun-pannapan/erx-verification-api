using System.Collections.Generic;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public abstract class PagingResponse<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Pages { get; set; }
        public int Total { get; set; }
        public bool HasMore { get; set; }
        public List<T> Applications { get; set; }
    }
}
