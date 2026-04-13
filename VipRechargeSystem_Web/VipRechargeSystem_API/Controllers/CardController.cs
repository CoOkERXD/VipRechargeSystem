using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.CardApp.Interface;
using VipRechargeSystem_Service.WriteOffApp.Dtos;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    [CtmAuthorizationFilter]
    public class CardController : ControllerBase
    {
        private readonly ICardService _cardService;

        public CardController(ICardService cardService)
        {
            this._cardService = cardService;
        }
        [HttpGet("Card")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
        public async Task<List<CardDto>> GetCardsDtoAsync(long memberId, int page = 1, int take = 20)
        {
            var storeId = Convert.ToInt64(HttpContext.Items[JwtClaimTypeConsts.STORE_ID]);
            var result = await _cardService.GetCardsDtoAsync(memberId, storeId, page, take);
            return result;
        }
        [HttpGet("MemberCard")]
        public async Task<CardDto> GetMemberCardDtoAsync(long memberId)
        {
            var result = (await GetCardsDtoAsync(memberId, 1, 20)).FirstOrDefault();
            return result;
        }
        [HttpPost("Update")]
        public async Task<CardDto> UpdateCardForRechargeAsync(ChargeModel dto)
        {
            var result = await _cardService.UpdateCardAsync(dto);
            return result;
        }
        [HttpPost("Delete")]
        public async Task<bool> DeleteCardAsync(CardDeleteDto dto)
        {
            var result = await _cardService.DeleteCardAsync(dto);
            return result;
        }
        [HttpPost("UpdateDate")]
        public async Task<bool> UpdateCardDateAsync(CardUpdateDate dto)
        {
            var result = await _cardService.UpdateCardDateAsync(dto);
            return result;
        }
    }
}
