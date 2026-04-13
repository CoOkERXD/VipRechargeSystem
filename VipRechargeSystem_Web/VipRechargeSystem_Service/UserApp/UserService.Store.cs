using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.UserApp
{
    public partial class UserService
    {
        public async Task<Store> GetStoreAsync(long storeId)
        {
            var store = await _storeRepository.GetFirst(m => m.Id == storeId && !m.IsDeleted).FirstOrDefaultAsync();
            return store;
        }
    }
}
