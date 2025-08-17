using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using ERX.Axis.Data;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Pii.Queries.GetInvestorPiiQuery
{
    public class GetInvestorPiiQuery : IRequest<List<GetInvestorPiiQueryResult>>
    {
        [JsonIgnore]
        public string Token { get; set; }
        public List<string> Ids { get; set; }
    }

    internal class GetInvestorPiiQueryHandler : IRequestHandler<GetInvestorPiiQuery, List<GetInvestorPiiQueryResult>>
    {
        private readonly IEncryptionService _encryptionService;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;

        public GetInvestorPiiQueryHandler(
            IEncryptionService encryptionService,
            IMySqlRepository mySqlRepository,
            IExchangeRepository<Investor> investorRepository)
        {
            _encryptionService = encryptionService;
            _mySqlRepository = mySqlRepository;
            _investorRepository = investorRepository;
        }

        public async Task<List<GetInvestorPiiQueryResult>> Handle(GetInvestorPiiQuery request, CancellationToken cancellationToken)
        {
            var passphrase = await _encryptionService.GetPassphraseAsync(request.Token);
            if (string.IsNullOrWhiteSpace(passphrase)) return default;

            var ids =
                (from i in request.Ids
                 let decryptedId = _encryptionService.Decrypt(passphrase, i)
                 let id = int.TryParse(decryptedId, out var result) ? result : -1
                 select new
                 {
                     EncryptedId = i,
                     DecryptedId = decryptedId,
                     Id = id
                 }).ToList();

            var accountIds = await _mySqlRepository.GetUsernamesDictionaryAsync();
            var oktaIds =
                (from i in ids
                 let okta = accountIds.TryGetValue(i.Id, out var key) ? key : null
                 where !string.IsNullOrWhiteSpace(okta)
                 select new { OktaId = okta })
                .Select(e => e.OktaId)
                .Distinct()
                .ToList();

            var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f => oktaIds.Contains(f.OktaId)),
                cancellationToken);
            var investors = query.ToDictionary(k => k.OktaId, v => v);
            var results = new List<GetInvestorPiiQueryResult>();
            foreach (var id in ids)
            {
                if (!accountIds.TryGetValue(id.Id, out var oktaId))
                {
                    results.Add(new GetInvestorPiiQueryResult
                    {
                        Id = id.EncryptedId,
                        IsSuccess = false,
                        ErrorMessage = "Account not found"
                    });
                    continue;
                }

                if (!investors.TryGetValue(oktaId, out var investor))
                {
                    results.Add(new GetInvestorPiiQueryResult
                    {
                        Id = id.EncryptedId,
                        IsSuccess = false,
                        ErrorMessage = "Investor not found"
                    });
                    continue;
                }

                var bank = investor.BankAccounts?.FirstOrDefault(e => e.IsPrimary);
                results.Add(new GetInvestorPiiQueryResult
                {
                    Id = id.EncryptedId,
                    IsSuccess = true,
                    ErrorMessage = null,
                    NameThai = investor.IsCorporate
                        ? investor.CorporateNameTh
                        : $"{investor.ThailandIdCardName} {investor.ThailandIdCardLastName}",
                    NameEnglish = investor.IsCorporate
                        ? investor.CorporateNameEn
                        : $"{investor.GivenName} {investor.AdditionalName} {investor.FamilyName}".Replace("  ", " "),
                    IdentificationNumber = investor.IsCorporate
                        ? investor.CorporateTaxId
                        : investor.Nationality != "Thailand" ? null : $"{investor.ThailandIdCard?.Front?.IdNumber}",
                    Nationality = investor.Nationality,
                    BankAccountNumber = bank?.AccountNumber,
                    BankAddress = bank?.BankAddress?.FormattedAddress,
                    BankBranchCode = bank?.BankBranchCode,
                    BankBranchName = bank?.Branch,
                    BankName = bank?.BankName,
                    CurrentAddress = investor.HomeAddress?.FormattedAddress,
                    PassportNumber = investor.Nationality == "Thailand" ? null : $"{investor.Passport?.PassportNumber}",
                    PrimaryEmail = investor.EmailAddresses?.FirstOrDefault(e => e.IsPrimary)?.Address,
                    TelephoneNumber = investor.MobilePhone?.Text,
                    SwiftCode = bank?.SwiftCode,
                    IdCardAddress = investor.IsCorporate
                        ? investor.BusinessAddress?.FormattedAddress
                        : investor.OtherAddress?.FormattedAddress,
                    RevenueSharingMethod = investor.RevenueSharingMethodActivities
                                               ?.OrderByDescending(e => e.DateTime)
                                               .FirstOrDefault()
                                               ?.RevenueSharingMethod
                                           ?? (bank is null
                                               ? RevenueSharingMethod.CashBalance
                                               : RevenueSharingMethod.BankAccount)
                });
            }

            return results;
        }
    }
}
