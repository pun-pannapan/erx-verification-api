namespace Erx.Verification.Domain.Cosnstant
{
    public static class NdidStatusCode
    {
        public const int Request = 1; //1 is Null --> Not yet starting NDID flow
        public const int Pending = 100;
        public const int Success = 200;
        public const int Error = 400;
        public const int Rejected = 401;
    }
}
