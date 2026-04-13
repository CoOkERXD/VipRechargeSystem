using AutoMapper;
using Azure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_Core.Core;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.CardApp.Interface;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;
using VipRechargeSystem_Service.WriteOffApp.Dtos;

namespace VipRechargeSystem_Service.CardApp
{
    public partial class CardService : ICardService
    {
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<State> _stateRepository;
        private readonly IRepository<Member> _memberRepository;
        private readonly IRepository<Store> _storeRepository;
        private readonly IRepository<Image> _imageRepository;
        private readonly IRepository<WriteOff> _writeOffRepository;
        private readonly IRepository<Income> _incomeRepository;
        private readonly VipRechargeSystemDbContext _context;
        private readonly IMapper _mapper;

        public CardService(IRepository<Card> cardRepository,
                           IRepository<State> stateRepository,
                           IRepository<Member> memberRepository,
                           IRepository<Store> storeRepository,
                           IRepository<Image> imageRepository,
                           IRepository<WriteOff> writeOffRepository,
                           IRepository<Income> incomeRepository,
                           VipRechargeSystemDbContext context,
                           IMapper mapper)
        {
            this._cardRepository = cardRepository;
            this._stateRepository = stateRepository;
            this._memberRepository = memberRepository;
            this._storeRepository = storeRepository;
            this._imageRepository = imageRepository;
            this._writeOffRepository = writeOffRepository;
            this._incomeRepository = incomeRepository;
            this._context = context;
            this._mapper = mapper;
        }
        public async Task<List<CardDto>> GetCardsDtoAsync(long memberId, long storeId, int page = 1, int take = 20)
        {
            var cards = await GetCardsAsync(memberId, storeId, page, take);
            var members = await GetMembersAsync(cards.Where(m => m.MemberId == memberId).Select(m => m.MemberId).FirstOrDefault());
            var states = await GetStatesAsync(cards.Select(m => m.StateId).ToArray());
            var stores = await GetStoresAsync(cards.Select(m => m.StoreId).ToArray());
            //var images = await GetImagesAsync(members.Select(m => m.Guid).ToArray());
            var dtos = _mapper.Map<List<CardDto>>(cards);
            foreach (var dto in dtos)
            {
                dto.MemberName = members.Where(m => m.Id == memberId && !m.IsDeleted).Select(m => m.Name).FirstOrDefault();
                dto.StoreName = stores.Where(m => m.Id == dto.StoreId && !m.IsDeleted).Select(m => m.Name).FirstOrDefault();
                dto.StateName = states.Where(m => m.Id == dto.StateId && !m.IsDeleted).Select(m => m.StateName).FirstOrDefault();
            }
            return dtos;
        }
        public async Task<CardDto> UpdateCardAsync(ChargeModel cardRechargeDto)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                var Card = await GetCardDtoAsync(cardRechargeDto.CardId);
                Card.ExpirationTime = cardRechargeDto.ExpirationTime;
                if (cardRechargeDto.IsRecharge)
                {
                    Card.Money += cardRechargeDto.Money;
                    Card.Times += cardRechargeDto.Times;
                }
                else
                {
                    Card.Money -= cardRechargeDto.Money;
                    Card.Times -= cardRechargeDto.Times;
                }
                WriteOff writeOff = new WriteOff()
                {
                    CardId = cardRechargeDto.CardId,
                    Date = DateTime.Now,
                    IsRecharge = cardRechargeDto.IsRecharge,
                    Money = cardRechargeDto.Money,
                    Times = cardRechargeDto.Times,
                    StoreId = Card.StoreId,
                    UserId = cardRechargeDto.UserId
                };
                var result = await _cardRepository.UpdateAsync(Card);
                await _writeOffRepository.AddAsync(writeOff);
                var dto = _mapper.Map<CardDto>(result);
                transactionScope.Complete();

                //var todayIncome = await _incomeRepository.GetFirst(m => m.Date == DateOnly.FromDateTime(DateTime.Now)).FirstOrDefaultAsync();
                //if (todayIncome == null)
                //{
                //    throw new Exception("日期错误");
                //}
                //todayIncome.Money += cardRechargeDto.Money;
                //todayIncome.Times++;
                //await _incomeRepository.UpdateAsync(todayIncome);
                return dto;
            }
            catch (Exception)
            {
                transactionScope.Dispose();
                throw;
            }
        }
        public async Task<bool> DeleteCardAsync(CardDeleteDto cardDeleteDto)
        {
            var card = await _cardRepository.GetFirst(m => m.MemberId == cardDeleteDto.MemberId && !m.IsDeleted).FirstOrDefaultAsync();
            if (card == null)
            {
                return false;
            }
            _context.Attach(card);
            card.IsDeleted = true;
            _context.Entry(card).Property(m => m.IsDeleted).IsModified = true;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateCardDateAsync(CardUpdateDate cardUpdate)
        {
            var card = await _cardRepository.GetFirst(m => m.Id == cardUpdate.CardId).FirstOrDefaultAsync();
            _context.Attach(card);
            card.ExpirationTime = cardUpdate.Date;
            _context.Entry(card).Property(m => m.CreateTime).IsModified = true;
            var result = await _context.SaveChangesAsync() > 0;
            return result;
        }
        //public async Task<CardDto> UpdateCardDebitUpdateDtoAsync(ChargeModel cardRechargeDto)
        //{
        //    var Card = await GetCardDtoAsync(cardRechargeDto.CardId);
        //    Card.ExpirationTime = cardRechargeDto.ExpirationTime;
        //    Card.Money -= cardRechargeDto.Money;
        //    Card.Times -= cardRechargeDto.Times;
        //    WriteOff writeOff = new WriteOff()
        //    {
        //        CardId = cardRechargeDto.CardId,
        //        Date = DateTime.Now,
        //        IsRecharge = cardRechargeDto.IsRecharge,
        //        Money = cardRechargeDto.Money,
        //        Times = cardRechargeDto.Times,
        //        StoreId = Card.StoreId,
        //        UserId = cardRechargeDto.UserId
        //    };
        //    using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        //    try
        //    {
        //        var result = await _cardRepository.UpdateAsync(Card);
        //        await _writeOffRepository.AddAsync(writeOff);
        //        var dto = _mapper.Map<CardDto>(result);
        //        transactionScope.Complete();
        //        return dto;
        //    }
        //    catch (Exception)
        //    {
        //        transactionScope.Dispose();
        //        throw;
        //    }
        //}
    }
}