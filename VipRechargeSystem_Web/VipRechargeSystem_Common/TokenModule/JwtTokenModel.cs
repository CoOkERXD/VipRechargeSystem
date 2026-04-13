using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.TokenModule.Interface;

namespace VipRechargeSystem_Common.TokenModule
{
    public class JwtTokenModel : ITokenModel
    {
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int Expires { get; set; }
        public string Security { get; set; }
        public long Id { get; set; }
        public string? Name { get; set; }
        public long StoreId { get; set; }

        public List<Claim> GetClaims()
        {
            return new List<Claim>
            {
                new Claim(JwtClaimTypeConsts.ID, Id.ToString()),
                new Claim(JwtClaimTypeConsts.USER_NAME, Name),
                new Claim(JwtClaimTypeConsts.STORE_ID, StoreId.ToString())
            };
        }
    }
}
