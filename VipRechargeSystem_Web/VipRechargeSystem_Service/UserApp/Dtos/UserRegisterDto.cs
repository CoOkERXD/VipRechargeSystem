using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.Enums;

namespace VipRechargeSystem_Service.UserApp.Dtos
{
    public class UserRegisterDto
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string LicenseKey { get; set; }
        public string StoreName { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public UserRoleEnum UserRole { get; set; }
    }
}
