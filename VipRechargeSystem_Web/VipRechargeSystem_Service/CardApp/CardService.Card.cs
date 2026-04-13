using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.CardApp.Dtos;

namespace VipRechargeSystem_Service.CardApp
{
    public partial class CardService
    {
        public async Task<List<Card>> GetCardsAsync(long memberId, long storeId, int page = 1, int take = 20)
        {
            var cards = await _cardRepository.GetList(m => m.MemberId == memberId && m.StoreId == storeId && !m.IsDeleted).OrderByDescending(m => m.Id).ToListAsync();
            return cards;
        }
        public async Task<Card> GetCardDtoAsync(long cardId)
        {
            var card = await _cardRepository.GetFirst(m => m.Id == cardId && !m.IsDeleted).FirstOrDefaultAsync();
            return card;
        }
        public async Task<Card> GetCardDtoByMemberIdAsync(long? memberId)
        {
            var card = await _cardRepository.GetFirst(m => m.MemberId == memberId && !m.IsDeleted).FirstOrDefaultAsync();
            return card;
        }
    }
}
