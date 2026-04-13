using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class MemberStoreMapping : BaseEntity
    {
        public long MemberId { get; set; }
        public long StoreId { get; set; }
    }
}
