using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.RoleApp.Interface;

namespace VipRechargeSystem_Service.IdentityApp
{
    public partial class RoleService : IRoleService
    {
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<UserRoleMapping> _userRoleMappingRepository;

        public RoleService(IRepository<Role> roleRepository,
                           IRepository<UserRoleMapping> userRoleMappingRepository)
        {
            this._roleRepository = roleRepository;
            this._userRoleMappingRepository = userRoleMappingRepository;
        }
        public async Task<Role> GetRoleByUserIdAsync(long userId)
        {
            var userRole = await _userRoleMappingRepository.GetFirst(m => m.UserId == userId).FirstOrDefaultAsync();
            var role = await _roleRepository.GetFirst(m => m.Id == userRole.RoleId).FirstOrDefaultAsync();
            return role;
        }
        public async Task<Role> GetRoleByRoleIdAsync(long roleId)
        {
            var userRole = await _userRoleMappingRepository.GetFirst(m => m.RoleId == roleId).FirstOrDefaultAsync();
            var role = await _roleRepository.GetFirst(m => m.Id == userRole.RoleId).FirstOrDefaultAsync();
            return role;
        }
    }
}
