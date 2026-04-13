using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.RoleApp.Interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _RoleService;

        public RoleController(IRoleService roleService)
        {
            _RoleService = roleService;
        }
        [HttpGet("RoleByUserId")]
        public async Task<Role> GetRoleByUserIdAsync(long userId)
        {
            var result = await _RoleService.GetRoleByUserIdAsync(userId);
            return result;
        }
        [HttpGet("RoleByRoleId")]
        public async Task<Role> GetRoleByRoleIdAsync(long roleId)
        {
            var result = await _RoleService.GetRoleByRoleIdAsync(roleId);
            return result;
        }
    }
}
