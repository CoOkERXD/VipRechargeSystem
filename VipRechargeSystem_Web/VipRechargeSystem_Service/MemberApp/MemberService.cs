using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.MemberApp.Dtos;
using VipRechargeSystem_Service.MemberApp.Interface;
using VipRechargeSystem_Service.MemberRegistrationApp.Dtos;

namespace VipRechargeSystem_Service.MemberApp
{
    public partial class MemberService : IMemberService
    {
        private readonly IRepository<Member> _memberRepository;
        private readonly IRepository<Image> _imageRepository;
        private readonly IRepository<MemberStoreMapping> _memberStoreRepository;
        private readonly IRepository<Card> _cardRepository;
        private readonly IMapper _mapper;

        public MemberService(IRepository<Member> memberRepository, IRepository<Image> imageRepository,
                             IRepository<MemberStoreMapping> memberStoreRepository,
                             IRepository<Card> cardRepository,
                             IMapper mapper)
        {
            this._memberRepository = memberRepository;
            this._imageRepository = imageRepository;
            this._memberStoreRepository = memberStoreRepository;
            this._cardRepository = cardRepository;
            this._mapper = mapper;
        }
    }
}