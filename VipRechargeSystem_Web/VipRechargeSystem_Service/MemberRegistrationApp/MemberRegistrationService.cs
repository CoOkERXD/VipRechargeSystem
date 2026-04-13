using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.MemberApp.Dtos;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;
using VipRechargeSystem_Service.MemberRegistrationApp.Interface;
using static System.Net.WebRequestMethods;

namespace VipRechargeSystem_Service.MemberRegistrationApp
{
    public class MemberRegistrationService : IMemberRegistrationService
    {
        private readonly IRepository<Member> _memberRepository;
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<MemberStoreMapping> _memberStoreRepository;
        private readonly IRepository<Image> _imageRepository;
        private readonly IRepository<WriteOff> _writeOffRepository;
        private readonly IRepository<Income> _incomeRepository;
        private readonly LocalEventBus<CardInsertDto> _localEventBus;
        private readonly IMapper _mapper;

        public MemberRegistrationService(IRepository<Member> memberRepository,
                                         IRepository<Card> cardRepository,
                                         IRepository<MemberStoreMapping> _memberStoreRepository,
                                         IRepository<Image> imageRepository,
                                         IRepository<WriteOff> writeOffRepository,
                                         IRepository<Income> incomeRepository,
                                         IMapper mapper)
        {
            this._memberRepository = memberRepository;
            this._cardRepository = cardRepository;
            this._memberStoreRepository = _memberStoreRepository;
            this._imageRepository = imageRepository;
            this._writeOffRepository = writeOffRepository;
            this._incomeRepository = incomeRepository;
            this._mapper = mapper;
        }
        public async Task<bool> RegisterMemberAsync(CardInsertDto cardInsertDto)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                //先查用户，如果不存在再创建
                bool isExist = false;
                var memberModel = await _memberRepository.GetFirst(m => m.UserName == cardInsertDto.UserName && !m.IsDeleted).FirstOrDefaultAsync();
                if (memberModel == null)
                {
                    Member newMember = new Member()
                    {
                        Gender = cardInsertDto.Gender,
                        Guid = Guid.NewGuid().ToString(),
                        Name = cardInsertDto.Name,
                        Phone = cardInsertDto.Phone,
                        UserName = cardInsertDto.UserName,
                        ImgId = 1,
                        IsDeleted = false,
                    };
                    memberModel = await _memberRepository.AddAsync(newMember);

                    Image newImage = new Image()
                    {
                        ImgUrl = "http://localhost:81/member.png",
                        OwnerId = memberModel.Guid,
                        IsDeleted = false,
                    };
                    var imageModel = await _imageRepository.AddAsync(newImage);
                    newMember.ImgId = imageModel.Id;
                    memberModel = await _memberRepository.UpdateAsync(newMember);

                    MemberStoreMapping newMemberStoreMapping = new MemberStoreMapping()
                    {
                        MemberId = memberModel.Id,
                        StoreId = cardInsertDto.StoreId,
                        IsDeleted = false,
                    };
                    await _memberStoreRepository.AddAsync(newMemberStoreMapping);
                }
                //var memberBelongStores = await _memberStoreRepository.GetList(m => m.MemberId == memberModel.Id).ToListAsync();
                var card = await _cardRepository.GetFirst(m => m.MemberId == memberModel.Id && !m.IsDeleted).FirstOrDefaultAsync();
                if (card is null)
                {
                    Card newCard = new Card()
                    {
                        CreateTime = DateOnly.FromDateTime(DateTime.Now),
                        ExpirationTime = cardInsertDto.ExpirationTime,
                        IsDeleted = false,
                        MemberId = memberModel.Id,
                        Money = cardInsertDto.Money,
                        Times = cardInsertDto.Times != 0 ? cardInsertDto.Times : null,
                        StateId = 1,
                        StoreId = cardInsertDto.StoreId,
                        No = $"CARD-{memberModel.Guid.Substring(0, 2)}-{memberModel.Id}",
                    };
                    var cardModel = await _cardRepository.AddAsync(newCard);

                    WriteOff newWriteOff = new WriteOff()
                    {
                        CardId = cardModel.Id,
                        Date = DateTime.Now,
                        IsDeleted = false,
                        IsRecharge = true,
                        Money = cardInsertDto.Money,
                        Times = cardInsertDto.Times != 0 ? cardInsertDto.Times : null,
                        StoreId = cardInsertDto.StoreId,
                        UserId = cardInsertDto.UserId,
                    };
                    await _writeOffRepository.AddAsync(newWriteOff);

                    var todayIncome = await _incomeRepository.GetFirst(m => m.Date == DateOnly.FromDateTime(DateTime.Now)).FirstOrDefaultAsync();
                    if (todayIncome == null)
                    {
                        throw new Exception("日期错误");
                    }
                    todayIncome.Money += cardInsertDto.Money;
                    todayIncome.Times++;
                    await _incomeRepository.UpdateAsync(todayIncome);

                    transactionScope.Complete();
                    return true;
                }
                //var memberDto = _mapper.Map<MemberDto>(newMember);
                //var cardDto = _mapper.Map<CardDto>(newMember);
                return false;
            }
            catch (Exception)
            {
                transactionScope.Dispose();
                throw;
            }
        }
    }
}
