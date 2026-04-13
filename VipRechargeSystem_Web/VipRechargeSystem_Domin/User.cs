using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class User : BaseEntity
    {
        public string Guid { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public long ImgId { get; set; }
        public long StoreId { get; set; }
    }
}
