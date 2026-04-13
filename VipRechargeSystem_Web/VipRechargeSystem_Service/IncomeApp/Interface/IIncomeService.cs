using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.IncomeApp.Interface
{
    public interface IIncomeService : ScopedTag
    {
        Task<Income> GetTodayIncomeAsync(DateOnly date);
    }
}