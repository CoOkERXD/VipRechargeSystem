using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class RechargePlan : BaseEntity
    {
        public string Guid { get; set; }
        public decimal ChargeMoney { get; set; }
        public int? Times { get; set; }
        public bool IsSelected { get; set; } = false;
        public long StoreId { get; set; }
    }
}
