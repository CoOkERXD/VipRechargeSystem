using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.MemberApp.Dtos
{
    public class MemberDtoForCardDetail
    {
        public string Guid { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public char Gender { get; set; }
        public string ImgUrl { get; set; }
        public CardForeMore Card { get; set; }
    }
}
