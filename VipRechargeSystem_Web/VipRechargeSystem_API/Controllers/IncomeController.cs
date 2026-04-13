using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.IncomeApp.Interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
    public class IncomeController : ControllerBase
    {
        private readonly IIncomeService _incomeService;

        public IncomeController(IIncomeService incomeService)
        {
            this._incomeService = incomeService;
        }
        [HttpGet("TodayIncome")]
        public async Task<Income> GetTodayIncomeAsync(DateOnly date)
        {
            var result = await _incomeService.GetTodayIncomeAsync(date);
            return result;
        }
    }
}
