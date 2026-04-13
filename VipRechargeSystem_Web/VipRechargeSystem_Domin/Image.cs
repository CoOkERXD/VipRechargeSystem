using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class Image : BaseEntity
    {
        public string ImgUrl { get; set; }
        public string OwnerId { get; set; }
    }
}
