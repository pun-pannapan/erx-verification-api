using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Sas;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Erx.Verification.Infrastructure.Services
{
    internal class BlobService : IBlobService
    {
        private readonly BlobContainerClient _client;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly BlobOptions _options;

        public BlobService(BlobContainerClient client, IDateTimeProvider dateTimeProvider, IOptions<BlobOptions> options)
        {
            _client = client;
            _dateTimeProvider = dateTimeProvider;
            _options = options.Value;
        }

        public async Task<FileResponse> UploadAsync(UploadFileRequest request)
        {
            await _client.CreateIfNotExistsAsync();
            var extension = Path.GetExtension(request.Filename);
            var fileId = $"{Guid.NewGuid():N}{extension}";
            var filename = $"{request.InvestorId}/{fileId}";
            var blob = _client.GetBlobClient(filename);
            request.MetaData ??= new Dictionary<string, string>();
            request.MetaData.Remove("Filename");
            request.MetaData.Add("Filename", HttpUtility.UrlEncode(request.Filename));
            request.MetaData.Remove("Extension");
            request.MetaData.Add("Extension", HttpUtility.UrlEncode(extension));

            var options = new BlobUploadOptions
            {
                Metadata = request.MetaData,
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = request.ContentType
                }
            };
            request.Content.Position = 0;
            var response = await blob.UploadAsync(request.Content, options);
            return new FileResponse
            {
                FileName = filename,
                FileId = fileId,
                FileDisplayName = request.Filename,
                AbsoluteUri = blob.Uri.AbsoluteUri,
                LastModifiedDateTime = response.Value.LastModified.UtcDateTime,
                Type = request.MetaData.TryGetValue("docType", out var docType) ? docType : null,
                MetaData = request.MetaData
            };
        }

        public async Task<Blob> GetBlobAsync(string fileName)
        {
            await _client.CreateIfNotExistsAsync();
            var blob = _client.GetBlockBlobClient(fileName);
            if (!await blob.ExistsAsync())
            {
                return default;
            }

            var properties = await blob.GetPropertiesAsync();
            var content = await blob.DownloadContentAsync();
            var metadata = properties.Value.Metadata;
            metadata.TryGetValue("Filename", out var displayName);
            var fileBlob = new Blob
            {
                Stream = content.Value.Content.ToStream(),
                FileDisplayName = HttpUtility.UrlDecode(displayName),
                ContentType = content.Value.Details.ContentType,
                FileName = blob.Name,
                Tags = metadata,
                UploadedDateTime = properties.Value.CreatedOn.UtcDateTime
            };
            fileBlob.Stream.Position = 0;
            return fileBlob;
        }

        public async Task<List<BlobInformation>> GetAllFilesAsync(string investorId)
        {
            var blobs = new List<BlobInformation>();
            // Call the listing operation and return pages of the specified size.
            var resultSegment = _client.GetBlobsByHierarchyAsync(prefix: $"{investorId}/").AsPages();

            await foreach (var blobPage in resultSegment)
            {
                // A hierarchical listing may return both virtual directories and blobs.
                foreach (var item in blobPage.Values)
                {
                    if (!item.IsBlob) continue;

                    // Write out the name of the blob.
                    var blobClient = _client.GetBlobClient(item.Blob.Name);
                    var properties = await blobClient.GetPropertiesAsync().ConfigureAwait(false);
                    var blob = item.Blob;
                    var metadata = properties.Value.Metadata;
                    if (!metadata.TryGetValue("Filename", out var displayName))
                    {
                        displayName = blob.Name.Replace($"{investorId}/", string.Empty);
                        displayName = HttpUtility.UrlDecode(displayName);
                    }
                    blobs.Add(new BlobInformation
                    {
                        FileDisplayName = displayName,
                        FileName = blob.Name.Replace($"{investorId}/", string.Empty),
                        Tags = metadata,
                        Type = metadata.TryGetValue("docType", out var docType) ? docType : null,
                        UploadedDateTime = properties.Value.CreatedOn.UtcDateTime
                    });
                }
            }

            return blobs;
        }

        public Uri GetDocumentUri(string blobName, int sasExpirationInMinutes = 10)
        {
            if (string.IsNullOrWhiteSpace(blobName)) return default;
            var startsOn = _dateTimeProvider.UtcNow;
            var expiresOn = _dateTimeProvider.UtcNow.AddMinutes(sasExpirationInMinutes);
            var blobSasBuilder = new BlobSasBuilder
            {
                StartsOn = startsOn,
                ExpiresOn = expiresOn,
                BlobContainerName = _options.ContainerName,
                BlobName = blobName,
                Resource = "b"
            };

            blobSasBuilder.SetPermissions(BlobSasPermissions.Read);
            var storageSharedKeyCredential = new StorageSharedKeyCredential(_options.AccountName, _options.ApiKey);
            return new UriBuilder
            {
                Scheme = "https",
                Host = $"{_options.AccountName}.blob.core.windows.net",
                Path = $"{_options.ContainerName}/{blobName}",
                Query = blobSasBuilder.ToSasQueryParameters(storageSharedKeyCredential).ToString()
            }.Uri;
        }

        public async Task DeleteAsync(string fileName, CancellationToken token)
        {
            await _client.CreateIfNotExistsAsync(cancellationToken: token);
            var blob = _client.GetBlockBlobClient(fileName);
            await blob.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: token);
        }
    }
}
