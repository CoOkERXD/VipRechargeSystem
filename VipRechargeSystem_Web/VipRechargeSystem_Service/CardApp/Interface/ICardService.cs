using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.WriteOffApp.Dtos;

namespace VipRechargeSystem_Service.CardApp.Interface
{
    public interface ICardService : ScopedTag
    {
        Task<bool> DeleteCardAsync(CardDeleteDto cardDeleteDto);
        Task<Card> GetCardDtoAsync(long cardId);
        Task<Card> GetCardDtoByMemberIdAsync(long? memberId);
        Task<List<Card>> GetCardsAsync(long memberId, long storeId, int page = 1, int take = 20);
        Task<List<CardDto>> GetCardsDtoAsync(long memberId, long storeId, int page = 1, int take = 20);
        Task<List<Image>> GetImagesAsync(params string[] guids);
        Task<List<Member>> GetMembersAsync(long memberId);
        Task<List<State>> GetStatesAsync(params long[] ids);
        Task<List<Store>> GetStoresAsync(params long[] ids);
        Task LocalEventGetCard(CardWriteOffDto cardWriteOffDto);
        Task<CardDto> UpdateCardAsync(ChargeModel cardRechargeDto);
        Task<bool> UpdateCardDateAsync(CardUpdateDate cardUpdate);
    }
}