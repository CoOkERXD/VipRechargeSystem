using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.RoleApp.Interface
{
    public interface IRoleService : ScopedTag
    {
        Task<Role> GetRoleByRoleIdAsync(long roleId);
        Task<Role> GetRoleByUserIdAsync(long userId);
    }
}