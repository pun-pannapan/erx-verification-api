using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using ERX.Axis.Data;
using MediatR;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Passport = ERX.Axis.Data.Passport;
using SuitabilityTest = ERX.Axis.Data.SuitabilityTest;

namespace Erx.Verification.Application.Kyc.External.Commands.CompleteKycCommand
{
    public class CompleteKycCommand : IRequest<CompleteKycCommandResult>
    {
        public string ReferenceId { get; set; }
        public string WebHookUrl { get; set; }
    }

    internal class CompleteKycCommandHandler : IRequestHandler<CompleteKycCommand, CompleteKycCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<Investor> _exchangeRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMatiService _matiService;
        private readonly IBlobService _blobService;

        public CompleteKycCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<Investor> exchangeRepository,
            IDateTimeProvider dateTimeProvider,
            IMatiService matiService,
            IBlobService blobService)
        {
            _kycRepository = kycRepository;
            _exchangeRepository = exchangeRepository;
            _dateTimeProvider = dateTimeProvider;
            _matiService = matiService;
            _blobService = blobService;
        }

        public async Task<CompleteKycCommandResult> Handle(CompleteKycCommand request, CancellationToken cancellationToken)
        {
            var kyc = await _kycRepository.GetEntityByIdAsync(request.ReferenceId);
            var investorId = Uuid.Parse(Guid.Parse(kyc.InvestorId));
            var datetime = _dateTimeProvider.UtcNow;
            var currentAddress = kyc.Address.Current ?? kyc.Address.HouseRegisteredAddress;

            var investor = new Investor
            {
                Id = investorId,
                OktaId = "GenerateOktaId",
                IsSedInvestor = true,
                LastModifiedDate = datetime.AddSeconds(1),
                IsUltimateBeneficialOwner = kyc.Family?.IsUltimateBeneficialOwner,
                IsSubmitConfirmed = true,
                SubmitConfirmedDateTime = datetime,
                ResidenceCountry = new Country
                {
                    CountryCode = currentAddress.Country.CountryShortName,
                    CountryName = currentAddress.Country.English
                },
                Nationality = string.Equals(kyc.Nationality.English, "Thai",
                    StringComparison.InvariantCultureIgnoreCase)
                    ? "Thailand"
                    : kyc.Nationality.English,
                MaritalStatus = kyc.Family.IsMarried!.Value ? MaritalStatus.Married : MaritalStatus.Single,
                Education = kyc.Occupation.EducationLevel.English,
                CompanyName = kyc.Occupation.CompanyName,
                Occupation = kyc.Occupation.Occupation.English,
                OccupationDescription = kyc.Occupation.Occupation.Description,
                BusinessType = kyc.Occupation.BusinessType.English,
                BusinessTypeDescription = kyc.Occupation.BusinessType.Description,
                JobTitle = kyc.Occupation.JobTitle.English,
                JobTitleDescription = kyc.Occupation.JobTitle.Description,
                IncomePerMonth = kyc.Occupation.IncomeInformation.IncomeRange.English,
                SourceOfIncome = kyc.Occupation.IncomeInformation.SourceOfIncome.English,
                SourceOfIncomeDesc = kyc.Occupation.IncomeInformation.SourceOfIncome.Description,
                CountrySourceOfIncome = new Country
                {
                    CountryCode = kyc.Occupation.IncomeInformation.Country.CountryShortName,
                    CountryName = kyc.Occupation.IncomeInformation.Country.English
                },
                RevenueSharingMethodActivities = new List<RevenueSharingMethodActivity>
                {
                    new() { RevenueSharingMethod = RevenueSharingMethod.CashBalance }
                },
                //InvestorType = 
                /*
                FatcaQuestions = new FatcaQuestions
                {
                    HasToPayUsTax = !kyc.Fatca.IsUsTaxPayer.HasValue && kyc.Fatca.IsUsTaxPayer!.Value,
                    IsHolderOfUsPermanentResidence = !kyc.Fatca.IsPermanentResident.HasValue && kyc.Fatca.IsPermanentResident!.Value,
                    IsUsCitizen = !kyc.Fatca.IsUsCitizen.HasValue && kyc.Fatca.IsUsCitizen!.Value
                },
                */
                GivenName = kyc.FirstNameEnglish,
                AdditionalName = kyc.MiddleNameEnglish,
                FamilyName = kyc.LastNameEnglish,
                FullName = string.Join(" ", new[] { kyc.FirstNameEnglish, kyc.MiddleNameEnglish, kyc.LastNameEnglish }.Where(e => !string.IsNullOrWhiteSpace(e))),
                NamePrefix = kyc.Title.English,
                DateOfBirth = kyc.DateOfBirth,
                EmailAddresses = new List<EmailAddress>
                {
                    new()
                    {
                        Address = kyc.EmailAddress,
                        IsPrimary = true
                    }
                },
                OtherAddress = MapAddress(kyc.Address.HouseRegisteredAddress),
                HomeAddress = MapAddress(kyc.Address.Current),

                BusinessAddress = MapAddress(kyc.Occupation.CompanyAddress),
                SpouseContact = kyc.Family.IsMarried!.Value
                    ? new SpouseContact
                    {
                        GivenName = kyc.Family.Spouse.FirstName,
                        AdditionalName = kyc.Family.Spouse.MiddleName,
                        FamilyName = kyc.Family.Spouse.LastName,
                        NamePrefix = kyc.Family.Spouse.Title.English
                    }
                    : null,
                IsPoliticallyExposed = kyc.Family.Pep.IsPep,
                PoliticalExposedPerson = kyc.Family.Pep.IsPep!.Value
                    ? new PoliticalExposedPerson
                    {
                        CreatedDateTime = datetime,
                        Name = kyc.Family.Pep.Name,
                        RelationshipDescription = kyc.Family.Pep.Relationship.Description,
                        Relationship = kyc.Family.Pep.Relationship.English
                    }
                    : null,
                ExtranetReferenceId = kyc.Id
            };

            MapSuitabilityTest(investor, kyc, datetime);

            if (string.Equals(kyc.Nationality.English, "Thai", StringComparison.InvariantCultureIgnoreCase))
            {
                MapNationalId(investor, kyc, datetime);
            }
            else
            {
                MapPassport(investor, kyc, datetime);
            }

            var verificationId = await StartMatiIdentificationAsync(kyc);
            investor.MatiReferenceId = verificationId;
            investor.MatiIdentityIds = new Dictionary<string, bool>
            {
                {verificationId, false}
            };

            investor.identityThirdParty = kyc.IdentityThirdParty;
            await _exchangeRepository.CreateEntityAsync(investor);
            return default;
        }

        private async Task<string> StartMatiIdentificationAsync(KycApplication kyc)
        {
            var id = Uuid.Parse(Guid.Parse(kyc.InvestorId));

            var nationalIdFront = _blobService.GetBlobAsync($"{id}/{kyc.NationalIdCard.FrontImageReferenceId}");
            var nationalIdBack = _blobService.GetBlobAsync($"{id}/{kyc.NationalIdCard.BackImageReferenceId}");
            var selfie = _blobService.GetBlobAsync($"{id}/{kyc.SelfieReferenceId}");
            var matiReferenceId = Guid.NewGuid().ToString("N");
            var verificationId = _matiService.CreateVerificationAsync(kyc.InvestorId, kyc.Id, matiReferenceId, true);

            // TODO: Update mati flow
            await Task.WhenAll(nationalIdFront, nationalIdBack, selfie, verificationId);

            //await _matiService.UploadDocument(verificationId.Result,
            //    new MatiVerificationContent
            //    {
            //        FileType = FileType.NationalIdFront,
            //        FileName = nationalIdFront.Result.FileDisplayName,
            //        ContentType = nationalIdFront.Result.ContentType,
            //        Stream = nationalIdFront.Result.Stream
            //    }, new MatiVerificationContent
            //    {
            //        FileType = FileType.NationalIdBack,
            //        FileName = nationalIdBack.Result.FileDisplayName,
            //        ContentType = nationalIdBack.Result.ContentType,
            //        Stream = nationalIdBack.Result.Stream
            //    }, new MatiVerificationContent
            //    {
            //        FileType = FileType.SelfieVideo,
            //        FileName = selfie.Result.FileDisplayName,
            //        ContentType = selfie.Result.ContentType,
            //        Stream = selfie.Result.Stream
            //    });
            return verificationId.Result;
        }

        private void MapSuitabilityTest(Investor investor, KycApplication kyc, DateTime datetime)
        {
            var suitTests = kyc.SuitabilityTest.Questions.Select(e => new
            {
                e.Number,
                Answer = new Answer
                {
                    Score = e.Score,
                    Text = e.Question
                }
            }).ToDictionary(k => k.Number, v => v.Answer);

            investor.SuitabilityTest = new SuitabilityTest
            {
                AcceptedRiskOfTradingDigitalAssets = kyc.SuitabilityTest.IsAcceptedRisk,
                Answer1 = suitTests[1],
                Answer2 = suitTests[2],
                Answer3 = suitTests[3],
                Answer4 = suitTests[4],
                Answer5 = suitTests[5],
                Answer6 = suitTests[6],
                Answer7 = suitTests[7],
                Answer8 = suitTests[8],
                Answer9 = suitTests[9],
                Answer10 = suitTests[10],
                Answer11 = suitTests[11],
                Answer12 = suitTests[12]
            };
        }

        private void MapNationalId(Investor investor, KycApplication kyc, DateTime datetime)
        {
            var thaiCultureInfo = new CultureInfo("th-TH");
            var engCultureInfo = new CultureInfo("en-US");
            var idCardFront = new ThailandIdCardFront
            {
                IdNumber = kyc.NationalIdCard.IdCardNumber,
                ConfirmedDateTime = datetime,
                CreatedDateTime = datetime,
                DateOfBirthTh = kyc.NationalIdCard.DateOfBirth?.ToString("d MMM yyyy", thaiCultureInfo),
                DateOfBirthEn = kyc.NationalIdCard.DateOfBirth?.ToString("d MMM. yyyy", engCultureInfo),
                DateOfExpiryTh = kyc.NationalIdCard.ExpiryDate?.ToString("d MMM yyyy", thaiCultureInfo),
                DateOfExpiryEn = kyc.NationalIdCard.ExpiryDate?.ToString("d MMM. yyyy", engCultureInfo),
                FileReferenceId = kyc.NationalIdCard.FrontImageReferenceId,
                FirstNameEn = kyc.NationalIdCard.FirstNameEnglish,
                LastNameEn = kyc.NationalIdCard.LastNameEnglish,
                NameTh = $"{kyc.NationalIdCard.FirstNameThai} {kyc.NationalIdCard.LastNameThai}"
            };
            var idCardBack = new ThailandIdCardBack
            {
                FileReferenceId = kyc.NationalIdCard.BackImageReferenceId,
                ConfirmedDateTime = datetime,
                CreatedDateTime = datetime,
                Laser = kyc.NationalIdCard.LaserId
            };
            var idCard = new ThailandIdCard
            {
                Front = idCardFront,
                Back = idCardBack
            };
            var fronts = new Stack<ThailandIdCardFront>();
            fronts.Push(idCardFront);
            var backs = new Stack<ThailandIdCardBack>();
            backs.Push(idCardBack);


            investor.ThailandIdCardName = kyc.FirstNameThai;
            investor.ThailandIdCardLastName = kyc.LastNameThai;
            investor.ThailandIdCard = idCard;
            investor.ThailandIdCardFronts = fronts;
            investor.ThailandIdCardBacks = backs;
        }

        private void MapPassport(Investor investor, KycApplication kyc, DateTime datetime)
        {
            var passport = new Passport
            {
                ConfirmedDateTime = datetime,
                CreatedDateTime = datetime,
                CountryCode = kyc.Passport.Country.CountryShortName,
                DateOfBirth = kyc.Passport.DateOfBirth.ToString("yyyy-MM-dd"),
                DateOfExpiry = kyc.Passport.ExpiryDate.ToString("yyyy-MM-dd"),
                FileReferenceId = kyc.Passport.ImageReferenceId,
                Surname = kyc.Passport.LastName,
                GivenName = kyc.Passport.FirstName,
                PassportNumber = kyc.Passport.PassportNumber
            };
            var passports = new Stack<Passport>();
            passports.Push(passport);

            investor.Passport = passport;
            investor.Passports = passports;

        }

        private PostalAddress MapAddress(AddressInformation address)
        {
            return string.Equals(address.Country.CountryShortName, "TH", StringComparison.InvariantCultureIgnoreCase)
                ? new PostalAddress
                {
                    Country = new Country
                    {
                        CountryCode = address.Country.CountryShortName,
                        CountryName = address.Country.English
                    },
                    Region = address.ThailandAddress.Province.English,
                    City = address.ThailandAddress.District.English,
                    Subregion = address.ThailandAddress.SubDistrict.English,
                    Housename = address.ThailandAddress.AddressNumber,
                    PostalCode = address.ThailandAddress.SubDistrict.PostalCode,
                    Street = address.ThailandAddress.Address1,
                    Neighborhood = address.ThailandAddress.Address2,
                    FormattedAddress = string.Join(" ", new[]
                    {
                        address.ThailandAddress.AddressNumber,
                        address.ThailandAddress.Address1,
                        address.ThailandAddress.Address2,
                        address.ThailandAddress.SubDistrict.English,
                        address.ThailandAddress.District.English,
                        address.ThailandAddress.Province.English,
                        address.ThailandAddress.SubDistrict.PostalCode
                    }.Where(e => !string.IsNullOrWhiteSpace(e)))
                }
                : new PostalAddress
                {
                    Country = new Country
                    {
                        CountryCode = address.Country.CountryShortName,
                        CountryName = address.Country.English
                    },
                    Region = address.ForeignAddress.State,
                    City = address.ForeignAddress.AddressNumber,
                    PostalCode = address.ForeignAddress.PostalCode,
                    Housename = address.ForeignAddress.AddressNumber,
                    Street = address.ForeignAddress.City,
                    FormattedAddress = string.Join(" ", new[]
                    {
                        address.ForeignAddress.AddressNumber,
                        address.ForeignAddress.Address1,
                        address.ForeignAddress.Address2,
                        address.ForeignAddress.City,
                        address.ForeignAddress.State,
                        address.ForeignAddress.PostalCode,
                        address.Country.English
                    }.Where(e => !string.IsNullOrWhiteSpace(e)))
                };
        }
    }
}
