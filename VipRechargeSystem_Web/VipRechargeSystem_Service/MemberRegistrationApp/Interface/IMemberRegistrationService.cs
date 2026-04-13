using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;

namespace VipRechargeSystem_Service.MemberRegistrationApp.Interface
{
    public interface IMemberRegistrationService : ScopedTag
    {
        Task<bool> RegisterMemberAsync(CardInsertDto cardInsertDto);
    }
}