using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using Erx.Verification.Application.CsvConverters;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecBankBranchMasterDataCommand
{
    public class UploadSecBankBranchMasterDataCommand : IRequest<UploadSecBankBranchMasterDataCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecBankBranchMasterDataCommandHandler : IRequestHandler<UploadSecBankBranchMasterDataCommand,
        UploadSecBankBranchMasterDataCommandResult>
    {
        private readonly IMasterDataRepository<BankMasterData> _bankRepository;
        private readonly IMasterDataRepository<BankBranchMasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecBankBranchMasterDataCommandHandler(
            IMasterDataRepository<BankBranchMasterData> repository,
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<BankMasterData> bankRepository)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _bankRepository = bankRepository;
        }

        public async Task<UploadSecBankBranchMasterDataCommandResult> Handle(UploadSecBankBranchMasterDataCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecBankBranchMasterDataCommandResult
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
            var bankQuery = await _bankRepository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Bank), cancellationToken);
            var banks = bankQuery.ToDictionary(k => k.Code);

            var branchQuery = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.BankBranch), cancellationToken);
            var currentBranches = branchQuery.ToDictionary(k => $"{k.BankCode}{k.Code}");
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    if (!banks.TryGetValue(record.BankCode, out var bank))
                    {
                        throw new ItemNotFoundException();
                    }

                    var key = $"{record.BankCode}{record.BranchCode}";
                    if (!currentBranches.TryGetValue(key, out var branch))
                    {
                        await _repository.CreateEntityAsync(new BankBranchMasterData
                        {
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            Type = MasterDataType.BankBranch,

                            BankCode = record.BankCode,
                            Code = record.BranchCode,
                            English = record.English,
                            Thai = record.Thai,
                            ModifiedDateTime = record.LastUpdateDateTime,
                            ParentIds = new List<string> { bank.Id }
                        });
                        result.Created++;
                        continue;
                    }

                    currentBranches.Remove(key);
                    if (record.BankCode == branch.BankCode &&
                        record.BranchCode == branch.Code &&
                        record.LastUpdateDateTime == branch.ModifiedDateTime &&
                        record.English == branch.English &&
                        record.Thai == branch.Thai)
                    {
                        result.Unchanged++;
                        continue;
                    }

                    branch.ParentIds = new List<string> { bank.Id };
                    branch.Code = record.BranchCode;
                    branch.ModifiedDateTime = record.LastUpdateDateTime;
                    branch.English = record.English;
                    branch.Thai = record.Thai;
                    await _repository.UpdateEntityAsync(branch);
                    result.Updated++;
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

            foreach (var branch in currentBranches)
            {
                branch.Value.IsDeleted = true;
                branch.Value.ModifiedDateTime = _dateTimeProvider.UtcNow;
                await _repository.UpdateEntityAsync(branch.Value);
            }
            result.Failed = result.Reasons.Count;
            return result;
        }
    }

    internal class FileTemplate
    {
        [Name("bank_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string BankCode { get; set; }
        [Name("bank_branch_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string BranchCode { get; set; }
        [Name("bank_branch_name_th")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string Thai { get; set; }
        [Name("bank_branch_name_en")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string English { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}
