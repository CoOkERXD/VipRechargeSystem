using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class BaseEntity
    {
        public long Id { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
