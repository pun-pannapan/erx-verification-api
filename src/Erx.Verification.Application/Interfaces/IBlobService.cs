using Erx.Verification.Domain.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IBlobService
    {
        Task<FileResponse> UploadAsync(UploadFileRequest request);
        Task<Blob> GetBlobAsync(string fileName);
        Uri GetDocumentUri(string blobName, int sasExpirationInMinutes = 10);
        Task<List<BlobInformation>> GetAllFilesAsync(string investorId);
        Task DeleteAsync(string fileName, CancellationToken token);
    }
}
