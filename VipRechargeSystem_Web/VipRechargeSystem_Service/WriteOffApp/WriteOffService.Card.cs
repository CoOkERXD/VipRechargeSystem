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
        public async Task<List<Card>> GetCards(params long[] ids)
        {
            var result = await _cardRepository.GetList(m => ids.Contains(m.Id) && !m.IsDeleted).ToListAsync();
            return result;
        }
    }
}
