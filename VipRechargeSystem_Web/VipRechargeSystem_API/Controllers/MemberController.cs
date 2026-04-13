using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.MemberApp.Dtos;
using VipRechargeSystem_Service.MemberApp.Interface;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;
using VipRechargeSystem_Service.UserApp.Dtos;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService,
                                LocalEventBus<CardInsertDto> localEventBus)
        {
            this._memberService = memberService;
        }
        [HttpGet("Members")]
        [CtmAuthorizationFilter]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
        public async Task<List<MemberDto>> GetMemberDtosAsync(int page = 1, int take = 20, string? searchText = null)
        {
            var storeId = Convert.ToInt64(HttpContext.Items[JwtClaimTypeConsts.STORE_ID]);
            var result = await _memberService.GetMembersAsync(page, take, searchText, storeId);
            return result;
        }
        [HttpGet("Member")]
        [CtmAuthorizationFilter]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
        public async Task<MemberDtoForCardDetail> GetMemberDtoAsync(long memberId)
        {
            var result = await _memberService.GetMemberAsync(memberId);
            return result;
        }
        [HttpGet("MemberByUserName")]
        public async Task<Member> GetMemberByUserNameAsync(string userName)
        {
            var result = await _memberService.GetMemberByMemberNameAsync(userName);
            return result;
        }
    }
}
