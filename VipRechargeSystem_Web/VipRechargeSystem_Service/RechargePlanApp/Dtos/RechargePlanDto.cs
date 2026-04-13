using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.RechargePlanApp.Dtos
{
    public class RechargePlanDto
    {
        public long Id { get; set; }
        public string Guid { get; set; }
        public decimal ChargeMoney { get; set; }
        public int? Times { get; set; }
        public bool IsSelected { get; set; }
        public long StoreId { get; set; }
    }
}
