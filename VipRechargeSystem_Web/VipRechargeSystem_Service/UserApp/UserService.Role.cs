using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.UserApp
{
    public partial class UserService
    {
        public async Task<List<Role>> GetRolesAsync(params long[] ids)
        {
            var userRolesMapping = await GetUserRolesMappingAsync(ids);
            var roles = await _roleRepository.GetList(m => userRolesMapping.Select(u => u.RoleId).ToArray().Contains(m.Id) && !m.IsDeleted).ToListAsync();
            return roles;
        }
        public async Task<List<UserRoleMapping>> GetUserRolesMappingAsync(params long[] ids)
        {
            var roles = await _userRoleRepository.GetList(m => ids.Contains(m.UserId) && !m.IsDeleted).ToListAsync();
            return roles;
        }
    }
}
