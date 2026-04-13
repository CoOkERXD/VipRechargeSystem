using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Service.StoreApp.Dtos;

namespace VipRechargeSystem_Service.StoreApp.Interface
{
    public interface IStoreService : ScopedTag
    {
        Task<StoreDto> GetStoreDtoAsync(long storeId);
    }
}