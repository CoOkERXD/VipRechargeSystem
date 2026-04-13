using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.CardApp
{
    public partial class CardService
    {
        public async Task<List<State>> GetStatesAsync(params long[] ids)
        {
            var states = await _stateRepository.GetList(m => ids.Contains(m.Id) && !m.IsDeleted).ToListAsync();
            return states;
        }
    }
}
