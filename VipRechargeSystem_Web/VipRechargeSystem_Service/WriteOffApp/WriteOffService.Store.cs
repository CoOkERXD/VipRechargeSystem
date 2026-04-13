using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.WriteOffApp
{
    public partial class WriteOffService
    {
        public async Task<List<Store>> GetStoresAsync(params long[] ids)
        {
            var stores = await _storeRepository.GetList(m => ids.Contains(m.Id) && !m.IsDeleted).ToListAsync();
            return stores;
        }
    }
}
