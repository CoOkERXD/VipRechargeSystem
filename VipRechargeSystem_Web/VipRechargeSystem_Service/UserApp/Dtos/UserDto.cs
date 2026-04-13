using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.UserApp.Dtos
{
    public class UserDto
    {
        public long Id { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string StoreName { get; set; }
        public string Name { get; set; }
        public string ImgUrl { get; set; }
        public Role Role { get; set; }
        public long StoreId { get; set; }
        public string StoreGuid { get; set; }
    }
}
