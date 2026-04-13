using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.TokenModule;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Service.LicenseApp.Dtos;
using VipRechargeSystem_Service.LicenseApp.Interface;
using VipRechargeSystem_Service.UserApp.Dtos;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    [CtmAuthorizationFilter]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS}")]
    public class LicenseCodeController : ControllerBase
    {
        private readonly ILicenseService _licenseService;
        private readonly IConfiguration _configuration;

        public LicenseCodeController(ILicenseService licenseService,
                                     IConfiguration configuration)
        {
            this._licenseService = licenseService;
            this._configuration = configuration;
        }

        [HttpGet("LicenseGenerate")]
        public async Task<string> GenerateLicenseCode()
        {
            var tokenModel = _configuration.GetSection("Jwt").Get<LicenseTokenModel>();
            tokenModel.StoreId = Convert.ToInt64(HttpContext.Items[JwtClaimTypeConsts.STORE_ID]);
            var token = GetToken(tokenModel);
            var licenseInfo = TokenHelper.VerifyLicense<LicenseTokenModel>(tokenModel, token);
            licenseInfo.StoreId = tokenModel.StoreId;
            SaveTokenModel saveTokenModel = new SaveTokenModel()
            {
                LicenseInfo = licenseInfo,
                Token = token
            };
            var licenseModel = await _licenseService.SaveLicenseCode(saveTokenModel);
            return token;
        }
        private string GetToken(LicenseTokenModel tokenModel)
        {
            var token = TokenHelper.CreateToken(tokenModel);
            return token;
        }
    }
}
