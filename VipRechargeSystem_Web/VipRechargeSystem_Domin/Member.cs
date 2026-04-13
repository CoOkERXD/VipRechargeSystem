using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class Member : BaseEntity
    {
        public string Guid { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public char Gender { get; set; }
        public long ImgId { get; set; }
    }
}
