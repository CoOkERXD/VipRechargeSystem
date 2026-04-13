using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.TokenModule.Dto;

namespace VipRechargeSystem_Service.LicenseApp.Dtos
{
    public class SaveTokenModel
    {
        public string Token { get; set; }
        public LicenseInfo LicenseInfo { get; set; }
    }
}
