using Erx.Verification.Application.IdentityVerifications.ResendMatiCommand;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.ApplicationCompletedCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.CreateNewForeignerRegisterCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.LivenessTestCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.OcrPassportCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.OcrThailandIdCardBackCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.OcrThailandIdCardFrontCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.OtherDocumentNewForeignerRegisterCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateAddressCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateExternalInvestorFlagCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateFamilyInformationCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateFatcaCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateFatcaTermsCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateKnowledgeTestCorrectAnswerCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateLivenessTestCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalIdCardBackCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalIdCardFrontCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalityCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidSelectIdpCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidSelectIdpCommandMock;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidTermsCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidTermsCommandMock;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateOccupationCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdatePassportCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestScoreCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestTermsAndConditionsCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateSummaryCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateTermsAndConditionsCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UploadMatiContentCommand;
using Erx.Verification.Application.Kyc.Internal.Queries.GetKnowledgeTestQuery;
using Erx.Verification.Application.Kyc.Internal.Queries.GetKnowledgeTestQuestionsQuery;
using Erx.Verification.Application.Kyc.Internal.Queries.GetKycStatusQuery;
using Erx.Verification.Application.Kyc.Internal.Queries.GetOtherDocumentQuery;
using Erx.Verification.Application.Kyc.Internal.Queries.GetRpInquiryQuery;
using Erx.Verification.Application.Kyc.Internal.Queries.GetStateQuery;
using Erx.Verification.Application.Kyc.Internal.Queries.GetStateValueQuery;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class KycController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IJsonSerializer _jsonSerializer;

        public KycController(IMediator mediator, IJsonSerializer jsonSerializer)
        {
            _mediator = mediator;
            _jsonSerializer = jsonSerializer;
        }

        [HttpGet]
        [Authorize]
        [Route("status")]
        [ProducesResponseType(typeof(GetKycStatusQueryResult), 200)]
        public async Task<IActionResult> GetStatusAsync(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKycStatusQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("")]
        [ProducesResponseType(typeof(GetStateQueryResult), 200)]
        public async Task<IActionResult> GetStateAsync(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStateQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("{id}/{state}")]
        public async Task<IActionResult> GetStateValueAsync([FromRoute] string id, [FromRoute] string state, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStateValueQuery
            {
                ApplicationId = id,
                State = state
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("{id}/other-document/foreign")]
        public async Task<IActionResult> GetOtherDocumentAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOtherDocumentQuery
            {
                ApplicationId = id
            }, cancellationToken);
            return Ok(result);
        }

        [HttpPatch]
        [Authorize]
        [Route("{id}/TermsAndConditions")]
        [ProducesResponseType(typeof(UpdateTermsAndConditionsCommandResult), 200)]
        public async Task<IActionResult> UpdateTermsAndConditionsAsync([FromRoute] string id, [FromBody] UpdateTermsAndConditionsCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //1
        [HttpPatch]
        [Authorize]
        [Route("{id}/Nationality")]
        [ProducesResponseType(typeof(UpdateNationalityCommandResult), 200)]
        public async Task<IActionResult> UpdateNationalityAsync([FromRoute] string id, [FromBody] UpdateNationalityCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Authorize]
        [Route("{id}/Passport")]
        [ProducesResponseType(typeof(OcrPassportCommandResult), 200)]
        public async Task<IActionResult> OcrPassportAsync([FromRoute] string id, [FromForm] FileUpload request, [FromQuery] bool retake, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new OcrPassportCommand
            {
                ApplicationId = id,
                File = request.File,
            }, cancellationToken);

            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);
            var mati = await _mediator.Send(new UploadMatiContentCommand
            {
                ApplicationId = id,
                FileType = FileType.Passport,
                IsRetake = retake,
                ContentType = request.File.ContentType,
                FileName = request.File.FileName,
                Stream = stream
            }, cancellationToken);

            result.IsMatiSuccess = mati.IsUploadSuccess;

            return Ok(result);
        }

        [HttpPatch]
        [Authorize]
        [Route("{id}/Passport")]
        [ProducesResponseType(typeof(UpdatePassportCommandResult), 200)]
        public async Task<IActionResult> UpdatePassportAsync([FromRoute] string id, [FromBody] UpdatePassportCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //2
        [HttpPost]
        [Authorize]
        [Route("{id}/NationalIdCardFront")]
        [ProducesResponseType(typeof(OcrThailandIdCardFrontCommandResult), 200)]
        public async Task<IActionResult> OcrThailandIdFrontAsync([FromRoute] string id, [FromForm] FileUpload request, [FromQuery] bool retake, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new OcrThailandIdCardFrontCommand
            {
                ApplicationId = id,
                File = request.File
            }, cancellationToken);

            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);

            var mati = await _mediator.Send(new UploadMatiContentCommand
            {
                ApplicationId = id,
                FileType = FileType.NationalIdFront,
                IsRetake = retake,
                ContentType = request.File.ContentType,
                FileName = request.File.FileName,
                Stream = stream,
            }, cancellationToken);

            result.IsMatiSuccess = mati.IsUploadSuccess;

            return Ok(result);
        }

        //Kyc Step
        //2
        [HttpPatch]
        [Authorize]
        [Route("{id}/NationalIdCardFront")]
        [ProducesResponseType(typeof(UpdateNationalIdCardFrontCommandResult), 200)]
        public async Task<IActionResult> UpdateThailandIdFrontAsync([FromRoute] string id, [FromBody] UpdateNationalIdCardFrontCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //3
        [HttpPost]
        [Authorize]
        [Route("{id}/NationalIdCardBack")]
        [ProducesResponseType(typeof(OcrThailandIdCardBackCommandResult), 200)]
        public async Task<IActionResult> OcrThailandIdBackAsync([FromRoute] string id, [FromForm] FileUpload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new OcrThailandIdCardBackCommand
            {
                ApplicationId = id,
                File = request.File
            }, cancellationToken);

            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);
            var mati = await _mediator.Send(new UploadMatiContentCommand
            {
                ApplicationId = id,
                FileType = FileType.NationalIdBack,
                ContentType = request.File.ContentType,
                FileName = request.File.FileName,
                Stream = stream
            }, cancellationToken);

            result.IsMatiSuccess = mati.IsUploadSuccess;

            return Ok(result);
        }

        //Kyc Step
        //3
        [HttpPatch]
        [Authorize]
        [Route("{id}/NationalIdCardBack")]
        [ProducesResponseType(typeof(UpdateNationalIdCardBackCommandResult), 200)]
        public async Task<IActionResult> UpdateThailandIdBackAsync([FromRoute] string id, [FromBody] UpdateNationalIdCardBackCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //4
        [HttpPost]
        [Authorize]
        [Route("{id}/LivenessTest")]
        public async Task<IActionResult> UpdateLivenessTestAsync([FromRoute] string id, [FromForm] FileUpload request, CancellationToken cancellationToken)
        {
            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);
            await _mediator.Send(new UploadMatiContentCommand
            {
                ApplicationId = id,
                FileType = FileType.SelfieVideo,
                ContentType = request.File.ContentType,
                FileName = request.File.FileName,
                Stream = stream
            }, cancellationToken);

            await _mediator.Send(new LivenessTestCommand
            {
                ApplicationId = id,
                File = request.File,
            }, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //4
        [HttpPatch]
        [Authorize]
        [Route("{id}/LivenessTest")]
        [ProducesResponseType(typeof(UpdateLivenessTestCommandResult), 200)]
        public async Task<IActionResult> UpdateLivenessTestStepAsync([FromRoute] string id, [FromBody] UpdateLivenessTestCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //New Kyc Step
        //4.1.1  NdidTerms,
        [HttpPatch]
        [Authorize]
        [Route("{id}/NdidTerms")]
        [ProducesResponseType(typeof(UpdateNdidTermsCommandResult), 200)]
        public async Task<IActionResult> UpdateNdidTermsAsync([FromRoute] string id, [FromBody] UpdateNdidTermsCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            request.IsUpgradeNdidTerms = false;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpPatch]
        [Authorize]
        [Route("{id}/UpgradeNdidTerms")]
        [ProducesResponseType(typeof(UpdateNdidTermsCommandResult), 200)]
        public async Task<IActionResult> UpdateNdidTermsForUpgradeAsync([FromRoute] string id, [FromBody] UpdateNdidTermsCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            request.IsUpgradeNdidTerms = true;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //New Kyc Step Mock Cancle
        //4.1.1  NdidTerms,
        [HttpPatch]
        [Authorize]
        [Route("{id}/NdidTermsMock")]
        [ProducesResponseType(typeof(UpdateNdidTermsCommandResultMock), 200)]
        public async Task<IActionResult> UpdateNdidTermsAsyncMock([FromRoute] string id, [FromBody] UpdateNdidTermsCommandMock request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //New Kyc Step
        //4.1.2  NdidSelectIdps
        [HttpPatch]
        [Authorize]
        [Route("{id}/NdidSelectIdps")]
        [ProducesResponseType(typeof(UpdateNdidSelectIdpCommandResult), 200)]
        public async Task<IActionResult> UpdateNdidSelectIdpsAsync([FromRoute] string id, [FromBody] UpdateNdidSelectIdpCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            request.IsUpgradeNdidSelectIdps = false;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Updategrade Kyc Step
        [HttpPatch]
        [Authorize]
        [Route("{id}/UpgradeNdidSelectIdps")]
        [ProducesResponseType(typeof(UpdateNdidSelectIdpCommandResult), 200)]
        public async Task<IActionResult> UpdateNdidSelectIdpsForUpgradeAsync([FromRoute] string id, [FromBody] UpdateNdidSelectIdpCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            request.IsUpgradeNdidSelectIdps = true;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //New Kyc Step
        //4.1.2  NdidSelectIdpsMock
        [HttpPatch]
        [Authorize]
        [Route("{id}/NdidSelectIdpsMock")]
        [ProducesResponseType(typeof(UpdateNdidSelectIdpCommandResult), 200)]
        public async Task<IActionResult> UpdateNdidSelectIdpsAsyncMock([FromRoute] string id, [FromBody] UpdateNdidSelectIdpCommandMock request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //5  House Registered Address
        [HttpPatch]
        [Authorize]
        [Route("{id}/Address")]
        [ProducesResponseType(typeof(UpdateAddressCommandResult), 200)]
        public async Task<IActionResult> UpdateAddressAsync([FromRoute] string id, [FromBody] UpdateAddressCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //6  Occupation
        [HttpPatch]
        [Authorize]
        [Route("{id}/Occupation")]
        [ProducesResponseType(typeof(UpdateOccupationCommandResult), 200)]
        public async Task<IActionResult> UpdateOccupationAsync([FromRoute] string id, [FromBody] UpdateOccupationCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //7  Family Information
        [HttpPatch]
        [Authorize]
        [Route("{id}/FamilyInformation")]
        [ProducesResponseType(typeof(UpdateFamilyInformationCommandResult), 200)]
        public async Task<IActionResult> UpdateFamilyInformationAsync([FromRoute] string id, [FromBody] UpdateFamilyInformationCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //8  Fatca
        [HttpPatch]
        [Authorize]
        [Route("{id}/Fatca")]
        [ProducesResponseType(typeof(UpdateFatcaCommandResult), 200)]
        public async Task<IActionResult> UpdateFatcaAsync([FromRoute] string id, [FromForm] FatcaUpload request, CancellationToken cancellationToken)
        {
            /*
            await _mediator.Send(new UpdateFatcaCommand
            {
                NextState = request.NextState,
                ApplicationId = id,
                IsPermanentResident = request.IsPermanentResident,
                IsSurrenderedCitizenship = request.IsSurrenderedCitizenship,
                IsUsTaxPayer = request.IsUsTaxPayer,
                IsUsCitizen = request.IsUsCitizen,
                W8Ben = request.W8Ben,
                W9 = request.W9,
                SurrenderCitizenship = request.SurrenderCitizenship
            }, cancellationToken);
            */
            return Ok();
        }

        //Kyc Step
        //9  Fatca Terms
        [HttpPatch]
        [Authorize]
        [Route("{id}/FatcaTerms")]
        [ProducesResponseType(typeof(UpdateNdidTermsCommandResult), 200)]
        public async Task<IActionResult> UpdateFatcaTermsAsync([FromRoute] string id, [FromBody] UpdateFatcaTermsCommand request, CancellationToken cancellationToken)
        {
            /*
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            */
            return Ok();
        }

        //Kyc Step
        //10  Suitability Test
        [HttpPatch]
        [Authorize]
        [Route("{id}/SuitTest1")]
        [Route("{id}/SuitTest2")]
        [Route("{id}/SuitTest3")]
        [Route("{id}/SuitTest4")]
        [Route("{id}/SuitTest5")]
        [Route("{id}/SuitTest6")]
        [Route("{id}/SuitTest7")]
        [Route("{id}/SuitTest8")]
        [Route("{id}/SuitTest9")]
        [Route("{id}/SuitTest10")]
        [Route("{id}/SuitTest11")]
        [Route("{id}/SuitTest12")]
        [ProducesResponseType(typeof(UpdateSuitabilityTestCommandResult), 200)]
        public async Task<IActionResult> UpdateSuitTestAsync([FromRoute] string id, [FromBody] UpdateSuitabilityTestCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //10  Suitability Test
        [HttpPatch]
        [Authorize]
        [Route("{id}/SuitTestScore")]
        [ProducesResponseType(typeof(UpdateSuitabilityTestScoreCommandResult), 200)]
        public async Task<IActionResult> UpdateSuitTestScoreAsync([FromRoute] string id, [FromBody] UpdateSuitabilityTestScoreCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step
        //11  Confirmation
        [HttpPatch]
        [Authorize]
        [Route("{id}/SuitTestTermsAndConditions")]
        [ProducesResponseType(typeof(UpdateSuitabilityTestTermsAndConditionsCommandResult), 200)]
        public async Task<IActionResult> UpdateSuitTestTermsAndConditionsAsync([FromRoute] string id, [FromBody] UpdateSuitabilityTestTermsAndConditionsCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        //Kyc Step 
        //12 KnowledgeTest
        [HttpGet]
        [Authorize]
        [Route("knowledge-test/questions")]
        public async Task<IActionResult> GetKnowledgeTestQuestionsAsync(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetKnowledgeTestQuestionsQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("knowledge-test/{id}/status")]
        public async Task<IActionResult> GetKnowledgeTestStatusAsync([FromRoute] string id, CancellationToken cancellationToken)
        {

            var result = await _mediator.Send(new GetKnowledgeTestQuery()
            {
                ApplicationId = id,
            }, cancellationToken);
            return Ok(result);
        }

        [HttpPatch]
        [Authorize]
        [Route("knowledge-test/{id}/last-correct-answer")]
        [ProducesResponseType(typeof(UpdateKnowledgeTestCorrectAnswerCommandResult), 200)]
        [ProducesResponseType(typeof(UpdateKnowledgeTestCorrectAnswerCommandResult), 410)]
        public async Task<IActionResult> UpdateKnowledgeTestCorrectAnswerAsync([FromRoute] string id, [FromBody] UpdateKnowledgeTestCorrectAnswerCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            var result = await _mediator.Send(request, cancellationToken);
            if (!result.IsFormIDExist) return StatusCode(StatusCodes.Status410Gone, result.Message);
            return Ok();
        }

        //Kyc Step
        //12  Summary
        //APPLICATIONS show in OC
        [HttpPatch]
        [Authorize]
        [Route("{id}/Summary")]
        [ProducesResponseType(typeof(UpdateSummaryCommandResult), 200)]
        public async Task<IActionResult> UpdateSummaryAsync([FromRoute] string id, [FromBody] UpdateSummaryCommand request, CancellationToken cancellationToken)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Route("{id}/ExternalSummary")]
        [ProducesResponseType(typeof(ApplicationCompletedCommandResult), 200)]
        public async Task<IActionResult> ExternalSummaryAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new ResendMatiCommand
            {
                ApplicationId = id
            }, cancellationToken);

            await _mediator.Send(new ApplicationCompletedCommand
            {
                ApplicationId = id
            }, cancellationToken);

            return Ok();
        }

        [HttpPost]
        [Route("{id}/ExternalInvestor")]
        [ProducesResponseType(typeof(ApplicationCompletedCommandResult), 200)]
        public async Task<IActionResult> ExternalInvestorAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateExternalInvestorFlagCommand
            {
                InvestorId = id
            }, cancellationToken);

            return Ok();
        }

        //External Api RP request
        //not use for our version
        [HttpPost]
        [Authorize]
        [Route("rp/inquire/idp")]
        public async Task<IActionResult> RpGetInquiryIdpAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/inquire/idp",
            }, cancellationToken);

            return Ok(result);
        }

        //External Api RP request
        //use for get idp list for us
        //RP Step 1
        [HttpPost]
        [Authorize]
        [Route("rp/inquire/onboard/idp")]
        public async Task<IActionResult> RpGetInquiryOnboardIdpAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/inquire/onboard/idp",
            }, cancellationToken);

            return Ok(result);
        }

        //External Api RP request
        //not use for now (suggest to get it once a day)
        //Step Manual additional update AS 
        [HttpPost]
        [Authorize]
        [Route("rp/inquire/as")]
        public async Task<IActionResult> RpGetInquiryAsAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/inquire/as",
            }, cancellationToken);

            return Ok(result);
        }

        //External Api RP request
        //manual get and set AS list
        //not use for now (suggest to get it once a day)
        [HttpPost]
        [Authorize]
        [Route("rp/inquire/as/price")]
        public async Task<IActionResult> RpGetInquiryAsPriceAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/inquire/as/price",
            }, cancellationToken);

            return Ok(result);
        }

        //External Api RP request
        //create rp request
        //RP Step 2
        [HttpPost]
        [Authorize]
        [Route("rp/request")]
        public async Task<IActionResult> RpRequestAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/request",
            }, cancellationToken);

            return Ok(result);
        }

        //External Api RP request
        //inquire as status
        //RP Step 3 After Callback
        //Or After RpRequestAsync
        [HttpPost]
        [Authorize]
        [Route("rp/inquire/request/status")]
        public async Task<IActionResult> RpInquiryStatusAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/inquire/request/status",
            }, cancellationToken);

            return Ok(result);
        }

        //External Api RP request
        //inquire as data
        //RP Step 4
        [HttpPost]
        [Authorize]
        [Route("rp/ndidrp/inquire/data")]
        public async Task<IActionResult> RpQnqueryDataAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/inquire/data",
            }, cancellationToken);

            return Ok(result);
        }

        //External Api RP request
        //close rp request
        //RP Step 5
        [HttpPost]
        [Authorize]
        [Route("rp/close/request")]
        public async Task<IActionResult> RpCloseRequestAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);
            var result = await _mediator.Send(new GetRpInquiryQuery
            {
                Body = body,
                EndPoint = "v1/ndidrp/close/request",
            }, cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        [Route("{id}/nfcpassport")]
        [Authorize]
        public async Task<IActionResult> NfcPassportAsync([FromRoute] string id, [FromForm] CreateNewForeignerRegisterCommand request, CancellationToken token)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, token);
            return Ok();
        }

        [HttpPost]
        [Authorize]
        [Route("{id}/other-document/foreign")]
        public async Task<IActionResult> OtherDocumentAsync([FromRoute] string id, [FromForm] OtherDocumentNewForeignerRegisterCommand request, CancellationToken token)
        {
            request.ApplicationId = id;
            await _mediator.Send(request, token);
            return Ok();
        }
    }
}
