using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_Service.CardApp.Interface;
using VipRechargeSystem_Service.WriteOffApp;
using VipRechargeSystem_Service.WriteOffApp.Dtos;
using VipRechargeSystem_Service.WriteOffApp.Interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    [CtmAuthorizationFilter]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
    public class WriteOffController : ControllerBase
    {
        private readonly IWriteOffService _writeOffService;
        private readonly ICardService _cardService;

        public WriteOffController(IWriteOffService writeOffService,
                                  ICardService cardService,
                                  LocalEventBus<CardWriteOffDto> localEventBus)
        {
            this._writeOffService = writeOffService;
            this._cardService = cardService;
            localEventBus.LocalEventHandle += _cardService.LocalEventGetCard;
        }
        [HttpGet("WriteOff")]
        public async Task<List<WriteOffDto>> GetWriteOffDtos(int page = 1, int take = 20)
        {
            var storeId = Convert.ToInt64(HttpContext.Items[JwtClaimTypeConsts.STORE_ID]);
            var result = await _writeOffService.GetWriteOffDtosAsync(page, take, storeId);
            return result;
        }
        [HttpGet("CardWriteOff")]
        public async Task<CardWriteOffDto> GetWriteOffDto(long memberId, DateTime startTime, DateTime endTime, int page = 1, int take = 20)
        {
            var storeId = Convert.ToInt64(HttpContext.Items[JwtClaimTypeConsts.STORE_ID]);
            var result = await _writeOffService.GetCardWriteOffDto(memberId, startTime, endTime, page, take, storeId);
            return result;
        }
    }
}
