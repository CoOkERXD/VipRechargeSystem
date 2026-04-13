using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.MemberApp.Dtos;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;

namespace VipRechargeSystem_Service.MemberApp.Interface
{
    public interface IMemberService : ScopedTag
    {
        Task<MemberDtoForCardDetail> GetMemberAsync(long memberId);
        Task<Member> GetMemberByMemberNameAsync(string memberName);
        Task<List<Image>> GetMemberImagesAsync(params long[] ids);
        Task<List<MemberDto>> GetMembersAsync(int page, int take, string? searchText = null, long storeId = 0);
    }
}