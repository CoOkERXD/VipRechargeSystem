using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Service.WriteOffApp.Dtos;

namespace VipRechargeSystem_Service.CardApp
{
    public partial class CardService
    {
        public async Task LocalEventGetCard(CardWriteOffDto cardWriteOffDto)
        {
            var card = await GetCardDtoByMemberIdAsync(cardWriteOffDto.MemberId);
            cardWriteOffDto.CardId = card.Id;
            //CardWriteOffDto newDto = new CardWriteOffDto()
            //{
            //WriteOffDtos = cardWriteOffDto.WriteOffDtos.Where(m => m.CardId == card.Id).ToList(),
            //};
            //cardWriteOffDto.SumMoney = newDto.WriteOffDtos.Where(m => m.IsRecharge).Sum(m => m.Money);
            //cardWriteOffDto.DebitCount = newDto.WriteOffDtos.Where(m => !m.IsRecharge).Count();
            //cardWriteOffDto.ChargeCount = newDto.WriteOffDtos.Where(m => m.IsRecharge).Count();
            //cardWriteOffDto.WriteOffDtos = newDto.WriteOffDtos;
        }
    }
}
