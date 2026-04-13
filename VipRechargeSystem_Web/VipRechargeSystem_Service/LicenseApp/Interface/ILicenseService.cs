using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.LicenseApp.Dtos;

namespace VipRechargeSystem_Service.LicenseApp.Interface
{
    public interface ILicenseService : ScopedTag
    {
        Task<LicenseCode> SaveLicenseCode(SaveTokenModel saveTokenModel);
    }
}