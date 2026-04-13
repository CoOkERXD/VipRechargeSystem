using VipRechargeSystem_Common.TokenModule.Dto;
using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.UserApp.Dtos;

namespace VipRechargeSystem_Service.UserApp.@interface
{
    public interface IUserService : ScopedTag
    {
        Task<Image> GetImageAsync(string guid);
        Task<List<Role>> GetRolesAsync(params long[] ids);
        Task<Store> GetStoreAsync(long storeId);
        Task<User> CheckLoginAsync(LoginDto dto);
        Task<UserDto> GetUserDtoAsync(LoginDto dto);
        Task<List<UserRoleMapping>> GetUserRolesMappingAsync(params long[] ids);
        Task<User> GetUserByIdAsync(long userId);
        Task<UserWithRoleDto> GetUserRoleDtoAsync(long userId);
        Task<bool> CreateUserAsync(UserRegisterDto userRegisterDto, long storeId = 0);
        Task<bool> CreatStaffAsync(UserRegisterDto userRegisterDto, LicenseInfo licenseInfo);
        Task<UserForMe> GetUserForAsync(long userId);
    }
}