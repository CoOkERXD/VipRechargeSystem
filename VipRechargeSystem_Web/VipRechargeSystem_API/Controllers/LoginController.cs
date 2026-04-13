using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.HttpResponseMsg;
using VipRechargeSystem_Common.TokenModule;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.UserApp.Dtos;
using VipRechargeSystem_Service.UserApp.@interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        public LoginController(IUserService userService,
                               IConfiguration configuration)
        {
            this._userService = userService;
            this._configuration = configuration;
        }
        [HttpPost("Login")]
        public async Task<HttpResponseMsg> CheckLogin(LoginDto dto)
        {
            var user = await _userService.GetUserDtoAsync(dto);

            if (user == null)
            {
                return new HttpResponseMsg
                {
                    Msg = "用户未找到",
                    StatusCode = StatusCodes.Status204NoContent,
                    Data = "账户名或密码错误"
                };
            }
            else
            {
                var tokenModel = _configuration.GetSection("Jwt").Get<JwtTokenModel>();
                var token = GetToken(tokenModel, user);
                return new HttpResponseMsg
                {
                    Msg = "OK",
                    StatusCode = StatusCodes.Status200OK,
                    Data = new
                    {
                        token,
                        user.Id,
                        user.StoreId,
                        user.Role
                    }
                };
            }
        }
        private string GetToken(JwtTokenModel jwtTokenModel, UserDto user)
        {
            jwtTokenModel.Id = user.Id;
            jwtTokenModel.Name = user.UserName;
            jwtTokenModel.StoreId = user.StoreId;
            var token = TokenHelper.CreateToken(jwtTokenModel, new List<Role>() { user.Role });
            return token;
        }
    }
}
