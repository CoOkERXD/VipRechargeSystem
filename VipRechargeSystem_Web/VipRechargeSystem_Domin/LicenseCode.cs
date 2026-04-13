using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class LicenseCode : BaseEntity
    {
        public string UniqueId { get; set; }
        public string Token { get; set; }
    }
}
