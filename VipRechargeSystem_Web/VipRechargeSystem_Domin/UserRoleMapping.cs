using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class UserRoleMapping : BaseEntity
    {
        public long UserId { get; set; }
        public long RoleId { get; set; }
    }
}
