using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.TokenModule.Interface;

namespace VipRechargeSystem_Common.TokenModule
{
    public class LicenseTokenModel : ITokenModel
    {
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int Expires { get; set; }
        public string Security { get; set; }
        public long StoreId { get; set; }
        public List<Claim> GetClaims()
        {
            return new List<Claim>()
            {
                new Claim("StoreId", StoreId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
        }
    }
}
