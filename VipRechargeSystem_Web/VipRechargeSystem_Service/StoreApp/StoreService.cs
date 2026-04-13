using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.StoreApp.Dtos;
using VipRechargeSystem_Service.StoreApp.Interface;

namespace VipRechargeSystem_Service.StoreApp
{
    public partial class StoreService : IStoreService
    {
        private readonly IRepository<Store> _storeRepository;
        private readonly IMapper _mapper;

        public StoreService(IRepository<Store> storeRepository, IMapper mapper)
        {
            this._storeRepository = storeRepository;
            this._mapper = mapper;
        }
        public async Task<StoreDto> GetStoreDtoAsync(long storeId)
        {
            var store = await _storeRepository.GetFirst(m => m.Id == storeId && !m.IsDeleted).FirstOrDefaultAsync();
            var dto = _mapper.Map<StoreDto>(store);
            return dto;
        }
    }
}
