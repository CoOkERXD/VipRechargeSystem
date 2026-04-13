using VipRechargeSystem_Core.IocTags;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.QRCoderApp.Dtos;

namespace VipRechargeSystem_Service.QRCoderApp.Interface
{
    public interface IQRCoderService : ScopedTag
    {
        Task<string> GetQRCode(CreateQRCodeDto createQRCodeDto, string foreUrl);
    }
}