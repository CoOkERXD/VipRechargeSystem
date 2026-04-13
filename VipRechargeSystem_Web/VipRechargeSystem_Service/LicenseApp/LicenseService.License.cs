using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.TokenModule.Dto;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.LicenseApp.Dtos;
using VipRechargeSystem_Service.LicenseApp.Interface;

namespace VipRechargeSystem_Service.LicenseApp
{
    public partial class LicenseService : ILicenseService
    {
        public async Task<LicenseCode> SaveLicenseCode(SaveTokenModel saveTokenModel)
        {
            LicenseCode code = new LicenseCode()
            {
                Token = saveTokenModel.Token,
                UniqueId = saveTokenModel.LicenseInfo.UniqueId,
            };
            var isOK = await _licenseRepository.AddAsync(code);
            return isOK;
        }
    }
}
