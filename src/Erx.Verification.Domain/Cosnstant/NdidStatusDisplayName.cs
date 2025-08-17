namespace Erx.Verification.Domain.Cosnstant
{
    public static class NdidStatusDisplayName
    {
        public const string Request = "Null"; // 1; //1 is Null --> Not yet starting NDID flow
        public const string Pending = "Requested";// 100;
        public const string Success = "Success";// 200;
        public const string Cancelled = "Cancelled";// 499;
        public const string Timeout = "Timeout";// 408;
        public const string Rejected = "Rejected";// 401;
        public const string Error = "Error";// 400;

    }
}