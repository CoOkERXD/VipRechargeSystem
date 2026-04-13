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
        public async Task<List<Member>> GetMembers(params long[] ids)
        {
            var members = await _memberRepository.GetList(m => ids.Contains(m.Id) && !m.IsDeleted).ToListAsync();
            return members;
        }
    }
}
