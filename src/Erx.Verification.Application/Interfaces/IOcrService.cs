using Erx.Verification.Domain.DataTransferObjects;
using System.IO;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IOcrService
    {
        Task<object> ReadPassportAsync(object rawObject);
        Task<OcrPassportResult> ReadPassportAsync(MemoryStream stream);
        Task<OcrThailandIdCardFrontResult> ReadThailandIdCardFrontAsync(MemoryStream stream, string investorGuid, string investorId);
        Task<OcrThailandIdCardBackResult> ReadThailandIdCardBackAsync(MemoryStream stream);
    }
}
