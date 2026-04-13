using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.TokenModule.Dto;
using VipRechargeSystem_Common.TokenModule.Interface;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.UserApp.Dtos;

namespace VipRechargeSystem_Service.UserApp
{
    public partial class UserService
    {
        public async Task<bool> CreatStaffAsync(UserRegisterDto userRegisterDto, LicenseInfo licenseInfo)
        {
            var license = await _licenseRepository.GetFirst(m => m.UniqueId == licenseInfo.UniqueId && !m.IsDeleted).FirstOrDefaultAsync();
            if (license == null)
            {
                return false;
            }
            var isOK = await CreateUserAsync(userRegisterDto, licenseInfo.StoreId);
            if (isOK)
            {
                _context.Attach(license);
                license.IsDeleted = true;
                _context.Entry(license).Property(m => m.IsDeleted).IsModified = true;
                await _context.SaveChangesAsync();
            }
            return isOK;
        }
    }
}
