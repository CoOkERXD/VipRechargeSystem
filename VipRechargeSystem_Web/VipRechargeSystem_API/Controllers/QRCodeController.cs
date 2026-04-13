using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VipRechargeSystem_API.Filters;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.QRCoderApp.Dtos;
using VipRechargeSystem_Service.QRCoderApp.Interface;

namespace VipRechargeSystem_API.Controllers
{
    [Route("api")]
    [ApiController]
    [CtmAuthorizationFilter]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = $"{TokenRoleConsts.ROLE_BOSS},{TokenRoleConsts.ROLE_STAFF}")]
    public class QRCodeController : ControllerBase
    {
        private readonly IQRCoderService _qRCoderService;
        private readonly IConfiguration _configuration;

        public QRCodeController(IQRCoderService qRCoderService,
                                IConfiguration configuration)
        {
            this._qRCoderService = qRCoderService;
            this._configuration = configuration;
        }
        [HttpPost("QRCode")]
        public async Task<string> GetQRCode(CreateQRCodeDto createQRCodeDto)
        {
            var foreUrl = _configuration.GetSection("foreUrl").Value;
            var result = await _qRCoderService.GetQRCode(createQRCodeDto, foreUrl);
            return result;
        }
    }
}
