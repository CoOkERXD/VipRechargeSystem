using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.TokenModule;
using VipRechargeSystem_Common.TokenModule.Interface;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.UserApp.Dtos;
using VipRechargeSystem_Service.UserApp.@interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        public UserController(IUserService userService, IConfiguration configuration)
        {
            this._userService = userService;
            this._configuration = configuration;
        }
        [HttpGet("UserWithRole")]
        [CtmAuthorizationFilter]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
        public async Task<UserWithRoleDto> GetUserRoleDtoAsync(long userId)
        {
            var result = await _userService.GetUserRoleDtoAsync(userId);
            return result;
        }
        [HttpPost("UserCreate")]

        public async Task<bool> CreateUserAsync(UserRegisterDto userRegisterDto)
        {
            var result = await _userService.CreateUserAsync(userRegisterDto);
            return result;
        }
        [HttpPost("StaffCreate")]
        public async Task<bool> CreateStaffAsync(UserRegisterDto userRegisterDto)
        {
            var tokenModel = _configuration.GetSection("Jwt").Get<LicenseTokenModel>();
            var licenseInfo = TokenHelper.VerifyLicense<LicenseTokenModel>(tokenModel, userRegisterDto.LicenseKey);
            var result = await _userService.CreatStaffAsync(userRegisterDto, licenseInfo);
            return result;
        }
        [HttpGet("User")]
        public async Task<UserForMe> GetUserForMeAsync(long userId)
        {
            var result = await _userService.GetUserForAsync(userId);
            return result;
        }
    }
}
