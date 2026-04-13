using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.MemberApp.Dtos
{
    public class MemberDto
    {
        public long Id { get; set; }
        public string Guid { get; set; }
        public string Name { get; set; }
        public string ImgUrl { get; set; }
    }
}