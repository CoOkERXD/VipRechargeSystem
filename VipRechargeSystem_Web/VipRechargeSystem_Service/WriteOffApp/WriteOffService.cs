using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.WriteOffApp.Dtos;
using VipRechargeSystem_Service.WriteOffApp.Interface;

namespace VipRechargeSystem_Service.WriteOffApp
{
    public partial class WriteOffService : IWriteOffService
    {
        private readonly IRepository<WriteOff> _writeOffRepository;
        private readonly IRepository<Member> _memberRepository;
        private readonly IRepository<Image> _imageRepository;
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<Store> _storeRepository;
        private readonly IRepository<User> _userRepositoty;
        private readonly LocalEventBus<CardWriteOffDto> _localEventBus;
        private readonly IMapper _mapper;

        public WriteOffService(IRepository<WriteOff> writeOffRepository,
                               IRepository<Member> memberRepository,
                               IRepository<Image> imageRepository,
                               IRepository<Card> cardRepository,
                               IRepository<Store> storeRepository,
                               IRepository<User> _userRepositoty,
                               LocalEventBus<CardWriteOffDto> localEventBus,
                               IMapper mapper)
        {
            this._writeOffRepository = writeOffRepository;
            this._memberRepository = memberRepository;
            this._imageRepository = imageRepository;
            this._cardRepository = cardRepository;
            this._storeRepository = storeRepository;
            this._userRepositoty = _userRepositoty;
            this._localEventBus = localEventBus;
            this._mapper = mapper;
        }

        public async Task<List<WriteOffDto>> GetWriteOffDtosAsync(int skip, int take, long? storeId = 0)
        {
            var writeOffs = await _writeOffRepository.GetList(m => m.StoreId == storeId && !m.IsDeleted, skip, take).ToListAsync();
            var cards = await GetCards(writeOffs.Select(m => m.CardId).ToArray());
            var stores = await GetStoresAsync(writeOffs.Select(m => m.StoreId).ToArray());
            var members = await GetMembers(cards.Select(m => m.MemberId).ToArray());
            var imges = await GetImages(members.Select(m => m.ImgId).ToArray());
            var users = await GetUsersAsync(writeOffs.Select(m => m.UserId).ToArray());
            var dtos = _mapper.Map<List<WriteOffDto>>(writeOffs);
            foreach (var dto in dtos)
            {
                //dto.MemberGuid = members.Where(m => cards.Where(c => c.Id == dto.CardId).Select(m => m.MemberId).Contains(m.Id)).Select(m => m.Name).FirstOrDefault();
                dto.MemberName = members.Where(m => cards.Where(c => c.Id == dto.CardId).Select(m => m.MemberId).Contains(m.Id)).Select(m => m.Name).FirstOrDefault();
                dto.StoreName = stores.Where(m => m.Id == dto.StoreId).Select(m => m.Name).FirstOrDefault();
                dto.UserName = users.Where(m => m.Id == dto.UserId).Select(m => m.UserName).FirstOrDefault();
                dto.ImgUrl = imges.Where(m => m.OwnerId == members.Where(m => cards.Where(c => c.Id == dto.CardId).Select(m => m.MemberId).Contains(m.Id)).Select(m => m.Guid).FirstOrDefault()).Select(m => m.ImgUrl).FirstOrDefault();

            }
            return dtos;
        }
        public async Task<List<WriteOffDto>> GetWriteOffDtosByCardIdAsync(int skip, int take, long? cardId, DateTime startTime, DateTime endTime, long? storeId = 0)
        {
            var writeOffs = await _writeOffRepository.GetList(m => m.StoreId == storeId &&
                                                                   m.CardId == cardId &&
                                                                   (m.Date >= startTime.Date && m.Date <= endTime.AddDays(1)) &&
                                                                   !m.IsDeleted,
                                                                   skip,
                                                                   take).
                                                                   ToListAsync();
            var cards = await GetCards(writeOffs.Select(m => m.CardId).ToArray());
            var stores = await GetStoresAsync(writeOffs.Select(m => m.StoreId).ToArray());
            var members = await GetMembers(cards.Select(m => m.MemberId).ToArray());
            var imges = await GetImages(members.Select(m => m.ImgId).ToArray());
            var users = await GetUsersAsync(writeOffs.Select(m => m.UserId).ToArray());
            var dtos = _mapper.Map<List<WriteOffDto>>(writeOffs);
            foreach (var dto in dtos)
            {
                //dto.MemberGuid = members.Where(m => cards.Where(c => c.Id == dto.CardId).Select(m => m.MemberId).Contains(m.Id)).Select(m => m.Name).FirstOrDefault();
                dto.MemberName = members.Where(m => cards.Where(c => c.Id == dto.CardId).Select(m => m.MemberId).Contains(m.Id)).Select(m => m.Name).FirstOrDefault();
                dto.StoreName = stores.Where(m => m.Id == dto.StoreId).Select(m => m.Name).FirstOrDefault();
                dto.UserName = users.Where(m => m.Id == dto.UserId).Select(m => m.UserName).FirstOrDefault();
                dto.ImgUrl = imges.Where(m => m.OwnerId == members.Where(m => cards.Where(c => c.Id == dto.CardId).Select(m => m.MemberId).Contains(m.Id)).Select(m => m.Guid).FirstOrDefault()).Select(m => m.ImgUrl).FirstOrDefault();

            }
            return dtos;
        }
        public async Task<CardWriteOffDto> GetCardWriteOffDto(long memberId, DateTime startTime, DateTime endTime, int page = 1, int take = 20, long storeId = 0)
        {
            //var writeOffDto = (await GetWriteOffDtosAsync(skip, take, storeId));
            CardWriteOffDto dto = new CardWriteOffDto()
            {
                MemberId = memberId,
            };
            await _localEventBus.Publish(dto);
            dto.WriteOffDtos = (await GetWriteOffDtosByCardIdAsync(page, take, dto.CardId, startTime, endTime, storeId));
            var SumMoney = await _writeOffRepository.GetList(m => m.CardId == dto.CardId && !m.IsDeleted).Where(m => m.IsRecharge && !m.IsDeleted).SumAsync(m => m.Money);
            var DebitCount = await _writeOffRepository.GetList(m => m.CardId == dto.CardId && !m.IsDeleted).Where(m => !m.IsRecharge && !m.IsDeleted).CountAsync();
            var ChargeCount = await _writeOffRepository.GetList(m => m.CardId == dto.CardId && !m.IsDeleted).Where(m => m.IsRecharge && !m.IsDeleted).CountAsync();
            dto.SumMoney = SumMoney;
            dto.DebitCount = DebitCount;
            dto.ChargeCount = ChargeCount;
            return dto;
        }
    }
}
