using AutoMapper;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.MemberApp.Dtos;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;
using VipRechargeSystem_Service.RechargePlanApp.Dtos;
using VipRechargeSystem_Service.StoreApp.Dtos;
using VipRechargeSystem_Service.UserApp.Dtos;
using VipRechargeSystem_Service.WriteOffApp.Dtos;

namespace VipRechargeSystem_Service
{
    public class VipRechargeSystemProfile : Profile
    {
        public VipRechargeSystemProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<User, UserForMe>();
            CreateMap<Member, MemberDto>();
            CreateMap<WriteOff, WriteOffDto>();
            CreateMap<Card, CardDto>();
            CreateMap<RechargePlan, RechargePlanDto>();
            CreateMap<Store, StoreDto>();
            CreateMap<Member, CardInsertDto>();
            CreateMap<Card, CardInsertDto>();
            CreateMap<Member, MemberDtoForCardDetail>();
            CreateMap<Card, CardForeMore>();
            CreateMap<RechargePlan, RechargePlanAdd>().ReverseMap();
        }
    }
}
