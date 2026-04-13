using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.WriteOffApp.Dtos;

namespace VipRechargeSystem_Service.WriteOffApp.Interface
{
    public interface IWriteOffService : ScopedTag
    {
        Task<List<Card>> GetCards(params long[] ids);
        Task<CardWriteOffDto> GetCardWriteOffDto(long memberId, DateTime startTime, DateTime endTime, int page = 1, int take = 20, long storeId = 0);
        Task<List<Image>> GetImages(params long[] ids);
        Task<List<Member>> GetMembers(params long[] ids);
        Task<List<Store>> GetStoresAsync(params long[] ids);
        Task<List<User>> GetUsersAsync(params long[] ids);
        Task<List<WriteOffDto>> GetWriteOffDtosAsync(int skip, int take, long? storeId = 0);
    }
}