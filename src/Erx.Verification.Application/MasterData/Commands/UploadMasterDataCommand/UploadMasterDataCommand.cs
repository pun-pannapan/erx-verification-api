using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadMasterDataCommand
{
    public class UploadMasterDataCommand : IRequest<UploadMasterDataCommandResult>
    {
        public IFormFile File { get; set; }
        public string Type { get; set; }
        public bool Overwrite { get; set; }
    }

    internal class UploadMasterDataCommandHandler : IRequestHandler<UploadMasterDataCommand, UploadMasterDataCommandResult>
    {
        private readonly IMediator _mediator;

        public UploadMasterDataCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<UploadMasterDataCommandResult> Handle(UploadMasterDataCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadMasterDataCommandResult
            {
                Reasons = new List<object>()
            };
            await using var stream = request.File.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                TrimOptions = TrimOptions.Trim
            });
            var line = 2;
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    var parents = record.Parents?.Split(",").Where(e => !string.IsNullOrWhiteSpace(e)).ToList();

                    await _mediator.Send(new CreateMasterDataCommand.CreateMasterDataCommand
                    {
                        Id = record.Id,
                        ParentIds = parents ?? new List<string>(),
                        English = record.English,
                        Thai = record.Thai,
                        Type = request.Type,
                        Code = record.Code,
                        Overwrite = request.Overwrite
                    }, cancellationToken);
                    result.Success++;
                }
                catch (Exception e)
                {
                    result.Reasons.Add(new
                    {
                        line = line,
                        reason = e.Message
                    });
                }
                finally
                {
                    line++;
                }
            }

            result.Failed = result.Reasons.Count;
            return result;
        }
    }

    internal class FileTemplate
    {
        [Name("id")]
        public string Id { get; set; }
        [Name("thai")]
        public string Thai { get; set; }
        [Name("eng")]
        public string English { get; set; }
        [Name("code")]
        public string Code { get; set; }
        [Name("parents")]
        public string Parents { get; set; }
    }
}
