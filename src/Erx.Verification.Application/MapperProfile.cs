using AutoMapper;
using Erx.Verification.Application.ApiKey.Queries.GetApiKeyQuery;
using Erx.Verification.Application.Kyc.Internal.Commands.CreateNewForeignerRegisterCommand;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;
using Erx.Verification.Application.MasterData.Commands.CreateMasterDataCommand;
using Erx.Verification.Application.MasterData.Commands.UpdateMasterDataCommand;
using Erx.Verification.Application.MasterData.Queries.ChildrenDataQuery;
using Erx.Verification.Application.MasterData.Queries.CountryMasterDataQuery;
using Erx.Verification.Application.MasterData.Queries.MasterDataQuery;
using Erx.Verification.Application.MasterData.Queries.NationalityMasterDataQuery;
using Erx.Verification.Application.MasterData.Queries.SubDistrictQuery;
using Erx.Verification.Application.MasterData.Queries.TitleDataQuery;
using Erx.Verification.Application.Mobile.Queries.GetInstrumentsQuery;
using Erx.Verification.Application.Mobile.Queries.GetLoyaltyProductQuery;
using Erx.Verification.Application.Mobile.Queries.GetUserAccountQuery;
using Erx.Verification.Application.Okta.Commands.UpdateLoyaltySettingCommand;
using Erx.Verification.Application.Verifications.Commands.CreateNfcVerificationCommand;
using Erx.Verification.Domain.ApexObjects;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using Erx.Verification.Domain.MySqlObjects;
using static Erx.Verification.Application.Kyc.Internal.Commands.OtherDocumentNewForeignerRegisterCommand.OtherDocumentNewForeignerRegisterCommandHandler;
using OccupationInformation = Erx.Verification.Domain.Models.Verification.Kyc.OccupationInformation;
using Passport = Erx.Verification.Domain.Models.Verification.Passport;

namespace Erx.Verification.Application
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<CreateNfcVerificationCommand, Passport>();
            CreateMap<CreateNewForeignerRegisterCommand, Passport>();
            CreateMap<NewForeignerDocument, Document>();

            CreateMap<AccountInformation, GetUserAccountQueryResult>();

            CreateMap<UpdateLoyaltySettingCommand, UpdateAccount>();

            CreateMap<LoyaltyProductInformation, GetLoyaltyProductQueryResult>();

            CreateMap<Instrument, GetInstrumentsQueryResult>();

            CreateMap<ApexGetLevel1, Level1>();

            CreateMap<Domain.Models.Sec.ApiKey, GetApiKeyQueryResult>();

            CreateMap<Domain.Models.Verification.MasterData.MasterData, CreateMasterDataCommandResult>();
            CreateMap<Domain.Models.Verification.MasterData.MasterData, MasterDataQueryResult>();
            CreateMap<Domain.Models.Verification.MasterData.MasterData, ChildrenDataQueryResult>();
            CreateMap<Domain.Models.Verification.MasterData.MasterData, UpdateMasterDataCommandResult>();
            CreateMap<CountryMasterData, CountryMasterDataQueryResult>();
            CreateMap<NationalityMasterData, NationalityMasterDataQueryResult>();
            CreateMap<TitleMasterData, TitleDataQueryResult>();
            CreateMap<TitleMasterData, MasterDataWithDescription>();
            CreateMap<SubDistrictMasterData, SubDistrictQueryResult>();
            CreateMap<KycApplication, GeneralInformation>();
            CreateMap<OccupationInformation, KycOps.Queries.GetKycApplicationByIdQuery.OccupationInformation>();
            CreateMap<Fatca, FatcaInformation>();
        }
    }
}
