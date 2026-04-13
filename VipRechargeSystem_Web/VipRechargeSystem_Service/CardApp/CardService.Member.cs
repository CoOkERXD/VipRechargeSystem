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
        public async Task<List<Member>> GetMembersAsync(long memberId)
        {
            var members = await _memberRepository.GetList(m => m.Id == memberId && !m.IsDeleted).ToListAsync();
            return members;
        }
    }
}
