using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.Md5Module;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.UserApp.Dtos;

namespace VipRechargeSystem_Service.UserApp
{
    public partial class UserService
    {
        public async Task<User> CheckLoginAsync(LoginDto dto)
        {
            //var w = dto.Password.ToMd5();
            var user = await _userRepository.GetFirst(m => m.UserName == dto.UserName && m.Password == dto.Password.ToMd5() && !m.IsDeleted).FirstOrDefaultAsync();
            if (user == null)
            {
                return null;
            }
            return user;
        }
        public async Task<User> GetUserByIdAsync(long userId)
        {
            var user = await _userRepository.GetFirst(m => m.Id == userId && !m.IsDeleted).FirstOrDefaultAsync();
            return user;
        }
    }
}
