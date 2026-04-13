using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Service.RechargePlanApp.Dtos;
using VipRechargeSystem_Service.RechargePlanApp.Interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    [CtmAuthorizationFilter]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
    public class RechargePlanController : ControllerBase
    {
        private readonly IRechargePlanService _rechargePlanService;

        public RechargePlanController(IRechargePlanService rechargePlanService)
        {
            this._rechargePlanService = rechargePlanService;
        }
        [HttpGet("RechargePlan")]
        public async Task<List<RechargePlanDto>> GetRechargePlanDtosAsync()
        {
            var storeId = Convert.ToInt64(HttpContext.Items[JwtClaimTypeConsts.STORE_ID]);
            var result = await _rechargePlanService.GetRechargePlanDtosAsync(storeId);
            return result;
        }
        [HttpPost("RechargePlanAdd")]
        public async Task<bool> AddRechargePlanAsync(List<RechargePlanAdd> rechargePlanAdd)
        {
            var result = await _rechargePlanService.AddRechargePlanAsync(rechargePlanAdd);
            return result;
        }
    }
}
