using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using ERX;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ThailandAddress = Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand.ThailandAddress;

namespace Erx.Verification.Application.ExtensionMethods
{
    public static class Validators
    {
        public static async Task<bool?> IsThaiNationalityAsync(IVerificationRepository<KycApplication> repository, string applicationId)
        {
            var application = await repository.GetEntityByIdAsync(applicationId);
            return application?.Nationality?.IsThai;
        }

        public static bool IsTitleRequiredDescription(string titleId)
        {
            return new[]
            {
                "807493c92fb6498eb1d10677d701113d",
                "7365b9980b224e49b3efdb45b8594bf7"
            }.Any(f => f == titleId);
        }

        public static IRuleBuilderOptions<T, string> AgeOverByDate<T>(this IRuleBuilder<T, string> ruleBuilder, int year, IDateTimeProvider dateTimeProvider)
        {
            return ruleBuilder
                .Must(e =>
                {
                    var dateOfBirth = dateTimeProvider.Parse(e);
                    var diff = new DateTime((dateTimeProvider.UtcNow - dateOfBirth).Ticks);
                    return (diff.Year - 1) > year;
                })
                .WithMessage($"{{PropertyName}} age must be over {year}");
        }

        public static IRuleBuilderOptions<T, string> MustNotExpired<T>(this IRuleBuilder<T, string> ruleBuilder, IDateTimeProvider dateTimeProvider)
        {
            return ruleBuilder
                .Must(e =>
                {
                    var expiryDate = dateTimeProvider.Parse(e);
                    return expiryDate > dateTimeProvider.UtcNow;
                })
                .WithMessage("{PropertyName} is expired");
        }

        public static IRuleBuilderOptionsConditions<T, ThailandAddress> ThailandAddressMustValid<T>(
            this IRuleBuilder<T, ThailandAddress> ruleBuilder,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            return ruleBuilder.CustomAsync(async (address, context, token) =>
            {
                var subDistrict = await subDistrictRepository.GetEntityByCodeAsync(address.SubDistrictCode, MasterDataType.SubDistrict, token: token);
                var district = await masterDataRepository.GetEntityByCodeAsync(address.DistrictCode, MasterDataType.District, token: token);
                var province = await masterDataRepository.GetEntityByCodeAsync(address.ProvinceCode, MasterDataType.Province, token: token);

                if (subDistrict is null) context.AddFailure($"Sub-District ({address.SubDistrictCode}) not found");
                if (district is null) context.AddFailure($"District ({address.DistrictCode}) not found");
                if (province is null) context.AddFailure($"Province ({address.ProvinceCode}) not found");

                if (subDistrict is not null && subDistrict.ParentIds.All(e => e != district?.Id))
                    context.AddFailure($"Sub-District {address.SubDistrictCode} does not belong to District {address.DistrictCode}");
                if (district is not null && district.ParentIds.All(e => e != province?.Id))
                    context.AddFailure($"District {address.DistrictCode} does not belong to Province {address.ProvinceCode}");
            });
        }

        public static IRuleBuilderOptionsConditions<T, IAddress> ThailandAddressMustValid<T>(
            this IRuleBuilder<T, IAddress> ruleBuilder,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            return ruleBuilder.CustomAsync(async (address, context, token) =>
            {
                var subDistrict = await subDistrictRepository.GetEntityByIdAsync(address.SubDistrictId, MasterDataType.SubDistrict);
                var district = await masterDataRepository.GetEntityByIdAsync(address.DistrictId, MasterDataType.District);
                var province = await masterDataRepository.GetEntityByIdAsync(address.ProvinceId, MasterDataType.Province);

                if (subDistrict is null) context.AddFailure($"Sub-District ({address.SubDistrictId}) not found");
                if (district is null) context.AddFailure($"District ({address.DistrictId}) not found");
                if (province is null) context.AddFailure($"Province ({address.ProvinceId}) not found");

                if (subDistrict is not null && subDistrict.ParentIds.All(e => e != district?.Id))
                    context.AddFailure($"Sub-District {address.SubDistrictId} does not belong to District {address.DistrictId}");
                if (district is not null && district.ParentIds.All(e => e != province?.Id))
                    context.AddFailure($"District {address.DistrictId} does not belong to Province {address.ProvinceId}");
            });
        }

        public static IRuleBuilderOptionsConditions<T, IOccupation> OccupationMustValid<T>(
            this IRuleBuilder<T, IOccupation> ruleBuilder,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            return ruleBuilder.CustomAsync(async (model, context, token) =>
            {
                var occupation = await masterDataRepository.GetEntityByIdAsync(model.OccupationId, MasterDataType.Occupation);
                var businessType = await masterDataRepository.GetEntityByIdAsync(model.BusinessTypeId, MasterDataType.BusinessType);
                var jobTitle = await masterDataRepository.GetEntityByIdAsync(model.JobTitleId, MasterDataType.JobTitle);

                if (jobTitle is not null && jobTitle.ParentIds.All(e => e != businessType?.Id))
                    context.AddFailure($"Job title {model.JobTitleId} does not belong to Business type {model.BusinessTypeId}");

                if (businessType is not null && businessType.ParentIds.All(e => e != occupation?.Id))
                    context.AddFailure($"Business type {model.BusinessTypeId} does not belong to Occupation {model.OccupationId}");

                if (occupation is null) context.AddFailure($"Occupation ({model.OccupationId}) not found");
            });
        }

        public static IRuleBuilderOptions<T, string> MasterDataIdMustExists<T, TEntity>(this IRuleBuilder<T, string> ruleBuilder, IMasterDataRepository<TEntity> masterDataRepository, MasterDataType type) where TEntity : Domain.Models.Verification.MasterData.MasterData
        {
            return ruleBuilder
                .MustAsync(async (code, token) =>
                {
                    var data = await masterDataRepository.GetEntityByIdAsync(code, type);
                    return data is not null;
                })
                .WithMessage($"{{PropertyName}}, '{{PropertyValue}}' not found for {type}");
        }

        public static IRuleBuilderOptions<T, string> MustValidInvestorId<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => Guid.TryParse(e, out _))
                .WithMessage("{PropertyName}, '{PropertyValue}' not valid investor ID");
        }

        public static IRuleBuilderOptions<T, string> MustValidInvestorUuid<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => Uuid.TryParse(e, out _))
                .WithMessage("{PropertyName}, '{PropertyValue}' not valid investor ID");
        }

        public static IRuleBuilderOptions<T, string> MustValidId<T>(this IRuleBuilder<T, string> ruleBuilder, IVerificationRepository<KycApplication> repository)
        {
            return ruleBuilder
                .MustAsync(async (code, token) =>
                {
                    var data = await repository.GetEntityByIdAsync(code);
                    return data is not null;
                })
                .WithMessage("{PropertyName}, '{PropertyValue}' not found");
        }

        public static IRuleBuilderOptions<T, string> MustValidId<T>(this IRuleBuilder<T, string> ruleBuilder, IVerificationRepository<KycApplicationChangeRequest> repository)
        {
            return ruleBuilder
                .MustAsync(async (code, token) =>
                {
                    var data = await repository.GetEntityByIdAsync(code);
                    return data is not null;
                })
                .WithMessage("{PropertyName}, '{PropertyValue}' not found");
        }

        public static IRuleBuilderOptions<T, string> MustValidMatiInformation<T>(this IRuleBuilder<T, string> ruleBuilder,
            IVerificationRepository<KycApplication> repository)
        {
            return ruleBuilder
                .MustAsync(async (code, token) =>
                {
                    var data = await repository.GetEntityByIdAsync(code);
                    if (data?.Nationality is null) return false;
                    if (string.IsNullOrWhiteSpace(data.SelfieReferenceId)) return false;
                    switch (data.Nationality.IsThai)
                    {
                        case true when
                            data.NationalIdCard is null ||
                            string.IsNullOrWhiteSpace(data.NationalIdCard.FrontImageReferenceId) ||
                            string.IsNullOrWhiteSpace(data.NationalIdCard.BackImageReferenceId):

                        case false when
                            data.Passport is null || string.IsNullOrWhiteSpace(data.Passport.ImageReferenceId):
                            return false;

                        default:
                            return true;
                    }
                })
                .WithMessage("Incomplete document for Mati verification");
        }

        public static IRuleBuilderOptions<T, string> MustNotDuplicatePhoneNumber<T>(this IRuleBuilder<T, string> ruleBuilder, string investorId, IExchangeRepository<Investor> repository)
        {
            return ruleBuilder
                .MustAsync(async (phoneNumber, token) =>
                {
                    var investors = await repository.QueryDefinitionAsync(e =>
                        e.Where(f => f.Id != investorId && f.MobilePhone != null && f.MobilePhone.Text != null), token);
                    var phoneNumbers = investors.Select(e => CleanPhoneNumber(e.MobilePhone.Text)).ToList();
                    return !phoneNumbers.Contains(CleanPhoneNumber(phoneNumber));
                })
                .WithMessage("Duplicate phone number");
        }

        private static string CleanPhoneNumber(string phoneNumber)
        {
            const string validDigits = "+1234567890";
            return phoneNumber.Aggregate(string.Empty,
                (current, p) => current + (validDigits.Any(e => e == p) ? p.ToString() : string.Empty));
        }

        public static IRuleBuilderOptions<T, string> MasterDataCodeMustExists<T, TEntity>(this IRuleBuilder<T, string> ruleBuilder, IMasterDataRepository<TEntity> masterDataRepository, MasterDataType type) where TEntity : Domain.Models.Verification.MasterData.MasterData
        {
            return ruleBuilder
                .MustAsync(async (code, token) =>
                {
                    var data = await masterDataRepository.GetEntityByCodeAsync(code, type, token: token);
                    return data is not null;
                })
                .WithMessage($"{{PropertyName}}, '{{PropertyValue}}' not found for {type}");
        }

        public static IRuleBuilderOptions<T, string> MustAllowedNationalities<T, TEntity>(this IRuleBuilder<T, string> ruleBuilder, IMasterDataRepository<TEntity> masterDataRepository, MasterDataType type) where TEntity : Domain.Models.Verification.MasterData.MasterData
        {
            return ruleBuilder
                .MustAsync(async (code, token) =>
                {
                    var data = await masterDataRepository.GetEntityByCodeAsync(code, type, token: token);
                    return data is not null;
                })
                .WithMessage("Nationality is not allowed");
        }

        public static IRuleBuilderOptions<T, IFormFile> FileNotEmpty<T>(this IRuleBuilder<T, IFormFile> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => e.Length > 0)
                .WithMessage("No content in file");
        }

        public static IRuleBuilderOptions<T, string> DateTimeFormat<T>(this IRuleBuilder<T, string> ruleBuilder, string format)
        {
            return ruleBuilder
                .Must(e => DateTime.TryParseExact(e, format, null, DateTimeStyles.AssumeUniversal, out _))
                .WithMessage(e => $"{{PropertyName}} invalid datetime format, use \"{format}\" format");
        }

        public static IRuleBuilderOptions<T, string> EnumType<T>(this IRuleBuilder<T, string> ruleBuilder, Type enumType)
        {
            return ruleBuilder
                .Must(e => Enum.TryParse(enumType, e, true, out _))
                .WithMessage(e => $"Invalid {{PropertyName}}, available values are [{string.Join(",", Enum.GetNames(enumType))}]");
        }

        public static IRuleBuilderOptions<T, string> ThaiIdCardNumber<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e =>
                {
                    var id = e.Replace(" ", string.Empty).Replace("-", string.Empty);
                    if (id.Length != 13) return false;

                    var digits = id
                        .Where(f => int.TryParse(f.ToString(), out _))
                        .Select(f => int.Parse(f.ToString()))
                        .ToList();

                    if (digits.Count != 13) return false;
                    var sum = 0;
                    for (var i = 0; i < digits.Count - 1; i++)
                    {
                        sum += digits[i] * (13 - i);
                    }
                    var mod = sum % 11;
                    var remainder = int.Parse((11 - mod).ToString().Last().ToString());
                    return remainder == digits.LastOrDefault();
                })
                .WithMessage("{PropertyName} '{PropertyValue}' invalid");
        }

        public static IRuleBuilderOptions<T, string> IsNotDuplicateThaiIdCardNumber<T>(this IRuleBuilder<T, string> builder, IExchangeRepository<Investor> repository, string investorId)
        {
            return builder
                .MustAsync(async (idCard, token) =>
                {
                    var trimmedIdCard = idCard.Replace(" ", string.Empty);
                    await foreach (var chunk in repository.QueryDefinitionAsyncEnumerable(
                                       e => e.Where(f => f.Id != investorId &&
                                                         f.ThailandIdCard != null &&
                                                         f.ThailandIdCard.Front != null &&
                                                         f.ThailandIdCard.Front.IdNumber != null &&
                                                         (f.ThailandIdCard.Front.IdNumber == idCard || f.ThailandIdCard.Front.IdNumber == trimmedIdCard) &&
                                                         f.AccountClosedDate == null &&
                                                         !f.IsRejectEmailSent), token))
                    {
                        if (chunk.Any())
                        {
                            return false;
                        }
                    }

                    return true;
                })
                .WithMessage("Duplicated ID card number (investor)");
        }

        public static IRuleBuilderOptions<T, string> IsNotDuplicateThaiIdCardNumber<T>(this IRuleBuilder<T, string> builder, IVerificationRepository<KycApplication> repository, string investorGuid)
        {
            return builder
                .MustAsync(async (idCard, token) =>
                {
                    var trimmedIdCard = idCard.Replace(" ", string.Empty);
                    await foreach (var chunk in repository.QueryDefinitionAsyncEnumerable(
                                       e => e.Where(f => f.InvestorId != investorGuid &&
                                                         f.NationalIdCard != null &&
                                                         (f.NationalIdCard.IdCardNumber == idCard || f.NationalIdCard.IdCardNumber == trimmedIdCard)),
                                       token))
                    {
                        if (chunk.Any())
                        {
                            return false;
                        }
                    }

                    return true;
                })
                .WithMessage("Duplicated KYC ID card number (application)");
        }

        public static IRuleBuilderOptions<T, string> Url<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => Uri.TryCreate(e, UriKind.Absolute, out _))
                .WithMessage("Invalid URL format");
        }

        public static IRuleBuilderOptions<T, string> FileExtension<T>(this IRuleBuilder<T, string> ruleBuilder, params string[] extensions)
        {
            return ruleBuilder
                .Must(e => extensions.Any(e.EndsWith))
                .WithMessage("Invalid file extension");
        }

        public static IRuleBuilderOptions<T, string> ValidateToken<T>(this IRuleBuilder<T, string> ruleBuilder,
            ICache cache) where T : OktaHttpContextRequest
        {
            return ruleBuilder
                .MustAsync(async (rootObject, requestToken, cancellationToken) =>
                {
                    var key = $"{nameof(CacheKey.VerificationToken)}.{rootObject.InvestorId}";
                    var token = await cache.GetRecordAsync<string>(key);
                    return !string.IsNullOrWhiteSpace(token) && token == requestToken;
                })
                .WithMessage("Invalid or expired token");
        }
    }
}
