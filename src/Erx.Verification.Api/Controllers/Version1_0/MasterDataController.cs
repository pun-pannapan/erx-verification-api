using Erx.Verification.Application.MasterData.Commands.CreateMasterDataCommand;
using Erx.Verification.Application.MasterData.Commands.ToggleDeleteMasterDataCommand;
using Erx.Verification.Application.MasterData.Commands.UpdateMasterDataCommand;
using Erx.Verification.Application.MasterData.Commands.UploadMasterDataCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecBankBranchMasterDataCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecBankMasterDataCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecChannelOfServiceCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecCountryCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecCustomerTypeCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecEducationCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecLocationCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecNationalityCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecTitleCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecUserChannelCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecWalletFlagCommand;
using Erx.Verification.Application.MasterData.Commands.UploadSecWalletTypeCommand;
using Erx.Verification.Application.MasterData.Queries.ChildrenDataQuery;
using Erx.Verification.Application.MasterData.Queries.CountryMasterDataQuery;
using Erx.Verification.Application.MasterData.Queries.MasterDataQuery;
using Erx.Verification.Application.MasterData.Queries.NationalityMasterDataQuery;
using Erx.Verification.Application.MasterData.Queries.SubDistrictQuery;
using Erx.Verification.Application.MasterData.Queries.TitleDataQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MasterDataController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MasterDataController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("upload")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadMasterDataAsync([FromForm] UploadMasterDataCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Created(string.Empty, result);
        }

        [HttpPost]
        [Route("upload/sec/bank")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecBankMasterDataAsync([FromForm] UploadSecBankMasterDataCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/bank-branch")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecBankBranchMasterDataAsync([FromForm] UploadSecBankBranchMasterDataCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/country")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecCountryMasterDataAsync([FromForm] UploadSecCountryCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/nationality")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecNationalityMasterDataAsync([FromForm] UploadSecNationalityCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/location")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecLocationMasterDataAsync([FromForm] UploadSecLocationCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/channel-of-service")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecChannelOfServiceMasterDataAsync([FromForm] UploadSecChannelOfServiceCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/customer-type")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecCustomerTypeMasterDataAsync([FromForm] UploadSecCustomerTypeCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/education-level")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecEducationLevelMasterDataAsync([FromForm] UploadSecEducationLevelCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/title")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecTitleMasterDataAsync([FromForm] UploadSecTitleCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/user-channel")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecUserChannelMasterDataAsync([FromForm] UploadSecUserChannelCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/wallet-flag")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecWalletFlagMasterDataAsync([FromForm] UploadSecWalletFlagCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("upload/sec/wallet-type")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UploadSecWalletTypeMasterDataAsync([FromForm] UploadSecWalletTypeCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> CreateMasterDataAsync([FromBody] CreateMasterDataCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Created(string.Empty, result);
        }

        [HttpGet]
        [Route("country")]
        public async Task<IActionResult> GetCountryMasterDataAsync([FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new CountryMasterDataQuery
            {
                Deleted = deleted
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("country/{id}")]
        public async Task<IActionResult> GetCountryMasterDataByIdAsync([FromRoute] string id, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new CountryMasterDataQuery
            {
                Id = id,
                Deleted = deleted
            }, token);
            return Ok(result.FirstOrDefault());
        }

        [HttpGet]
        [Route("nationality")]
        public async Task<IActionResult> GetNationalityMasterDataAsync([FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new NationalityMasterDataQuery
            {
                Deleted = deleted
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("nationality/{id}")]
        public async Task<IActionResult> GetNationalityMasterDataByIdAsync([FromRoute] string id, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new NationalityMasterDataQuery
            {
                Id = id,
                Deleted = deleted
            }, token);
            return Ok(result.FirstOrDefault());
        }

        [HttpGet]
        [Route("title")]
        public async Task<IActionResult> GetTitleMasterDataAsync([FromQuery] string type, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new TitleDataQuery
            {
                Type = type,
                Deleted = deleted
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("title/{id}")]
        public async Task<IActionResult> GetTitleMasterDataByIdAsync([FromRoute] string id, [FromQuery] string type, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new TitleDataQuery
            {
                Id = id,
                Type = type,
                Deleted = deleted
            }, token);
            return Ok(result.FirstOrDefault());
        }

        [HttpGet]
        [Route("subdistrict")]
        public async Task<IActionResult> GetSubDistrictMasterDataAsync([FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new SubDistrictQuery
            {
                Deleted = deleted
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("subdistrict/{id}")]
        public async Task<IActionResult> GetSubDistrictMasterDataByIdAsync([FromRoute] string id, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new SubDistrictQuery
            {
                Id = id,
                Deleted = deleted
            }, token);
            return Ok(result.FirstOrDefault());
        }

        [HttpGet]
        [Route("{parentId}/subdistrict")]
        public async Task<IActionResult> GetSubDistrictMasterByParentDataAsync([FromRoute] string parentId, CancellationToken token)
        {
            var result = await _mediator.Send(new SubDistrictQuery
            {
                ParentId = parentId
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("{type}")]
        public async Task<IActionResult> GetMasterDataByTypeAsync([FromRoute] string type, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new MasterDataQuery
            {
                Type = type,
                Deleted = deleted
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("{type}/{id}")]
        public async Task<IActionResult> GetMasterDataByIdAsync([FromRoute] string type, [FromRoute] string id, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new MasterDataQuery
            {
                Type = type,
                Id = id,
                Deleted = deleted
            }, token);

            return Ok(result.FirstOrDefault());
        }

        [HttpGet]
        [Route("{parentId}/children")]
        public async Task<IActionResult> GetChildrenMasterDataByIdAsync([FromRoute] string parentId, [FromQuery] bool deleted, CancellationToken token)
        {
            var result = await _mediator.Send(new ChildrenDataQuery
            {
                ParentId = parentId,
                Deleted = deleted
            }, token);
            return Ok(result);
        }

        [HttpPut]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> UpdateMasterDataAsync([FromBody] UpdateMasterDataCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpDelete]
        [Route("{type}/{id}")]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> DeleteMasterDataAsync([FromRoute] string type, [FromRoute] string id, CancellationToken token)
        {
            await _mediator.Send(new ToggleDeleteMasterDataCommand
            {
                Id = id,
                Type = type
            }, token);
            return Ok();
        }
    }
}

