using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.RechargePlanApp.Dtos;

namespace VipRechargeSystem_Service.RechargePlanApp.Interface
{
    public interface IRechargePlanService : ScopedTag
    {
        Task<bool> AddRechargePlanAsync(List<RechargePlanAdd> rechargePlanAdds);
        Task<List<RechargePlanDto>> GetRechargePlanDtosAsync(long storeId);
        Task<List<RechargePlan>> GetRechargePlansAsync(params long[] storeId);
        Task<List<RechargePlan>> GetRechargePlansByGuidAsync(params string[] guid);
    }
}