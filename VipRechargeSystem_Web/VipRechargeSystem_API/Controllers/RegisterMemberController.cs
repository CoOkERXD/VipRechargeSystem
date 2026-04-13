using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;
using VipRechargeSystem_Service.MemberRegistrationApp.Interface;
using VipRechargeSystem_Service.RechargePlanApp.Interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    public class RegisterMemberController : ControllerBase
    {
        private readonly IMemberRegistrationService _memberRegistrationService;
        private readonly IRechargePlanService _rechargePlanService;

        public RegisterMemberController(IMemberRegistrationService memberRegistrationService,
                                        IRechargePlanService rechargePlanService)
        {
            this._memberRegistrationService = memberRegistrationService;
            this._rechargePlanService = rechargePlanService;
        }
        [HttpPost("MemberRegister")]
        public async Task<bool> AddMemberAsync(CardInsertDto cardInsertDto)
        {
            var isValid = (await _rechargePlanService.GetRechargePlanDtosAsync(cardInsertDto.StoreId)).Any(m => m.ChargeMoney == cardInsertDto.Money || m.Times == cardInsertDto.Times);
            if (isValid)
            {
                var isOK = await _memberRegistrationService.RegisterMemberAsync(cardInsertDto);
                if (isOK)
                {
                    return true;
                }
                return false;
            }
            return false;
        }
    }
}
