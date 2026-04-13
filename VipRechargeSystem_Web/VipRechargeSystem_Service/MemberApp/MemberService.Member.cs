using Azure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.MemberApp.Dtos;

namespace VipRechargeSystem_Service.MemberApp
{
    public partial class MemberService
    {
        public async Task<List<MemberDto>> GetMembersAsync(int page, int take, string? searchText = null, long storeId = 0)
        {
            var memberStores = await _memberStoreRepository.GetList(m => m.StoreId == storeId && !m.IsDeleted, page, take).ToListAsync();
            var model = await _memberRepository.GetList(m => m.UserName == (searchText) && !string.IsNullOrWhiteSpace(searchText) && memberStores.Select(m => m.MemberId).Contains(m.Id) ||
                                                  (m.Name == searchText && !string.IsNullOrWhiteSpace(searchText)) && memberStores.Select(m => m.MemberId).Contains(m.Id) ||
                                                  (m.Phone.Substring(m.Phone.Length - 4) == searchText || m.Phone == searchText && !string.IsNullOrWhiteSpace(searchText)) && memberStores.Select(m => m.MemberId).Contains(m.Id) ||
                                                  string.IsNullOrWhiteSpace(searchText) &&
                                                  memberStores.Select(m => m.MemberId).Contains(m.Id) &&
                                                  !m.IsDeleted).
                                                  OrderByDescending(m => m.Id).ToListAsync();
            var imgs = await GetMemberImagesAsync(model.Select(m => m.ImgId).ToArray());
            var dtos = _mapper.Map<List<MemberDto>>(model);
            foreach (var dto in dtos)
            {
                dto.ImgUrl = imgs.Where(m => m.OwnerId == dto.Guid).Select(m => m.ImgUrl).FirstOrDefault();
            }
            return dtos;
        }
        public async Task<MemberDtoForCardDetail> GetMemberAsync(long memberId)
        {
            var memberStores = await _memberStoreRepository.GetFirst(m => m.MemberId == memberId && !m.IsDeleted).FirstOrDefaultAsync();
            var member = await _memberRepository.GetFirst(m => m.Id == memberId && !m.IsDeleted).FirstOrDefaultAsync();
            var img = (await GetMemberImagesAsync(member.ImgId)).FirstOrDefault();
            var card = await _cardRepository.GetFirst(m => m.MemberId == memberId && !m.IsDeleted).FirstOrDefaultAsync();
            var cardForMoreDto = _mapper.Map<CardForeMore>(card);
            var memberDto = _mapper.Map<MemberDtoForCardDetail>(member);
            memberDto.ImgUrl = img.ImgUrl;
            memberDto.Card = cardForMoreDto;
            return memberDto;
        }
        public async Task<Member> GetMemberByMemberNameAsync(string memberName)
        {
            var member = await _memberRepository.GetFirst(m => m.UserName == memberName && !m.IsDeleted).FirstOrDefaultAsync();
            return member;
        }
    }
}
