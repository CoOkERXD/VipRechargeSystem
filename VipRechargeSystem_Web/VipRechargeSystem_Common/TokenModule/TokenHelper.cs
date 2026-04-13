using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.TokenModule.Dto;
using VipRechargeSystem_Common.TokenModule.Interface;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Common.TokenModule
{
    public class TokenHelper
    {
        public static string CreateToken<T>(T tokenModel, List<Role> roles = null) where T : ITokenModel
        {
            var claims = tokenModel.GetClaims();
            if (roles is not null)
            {
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.Name));
                }
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenModel.Security));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: tokenModel.Issuer,
                audience: tokenModel.Audience,
                expires: DateTime.UtcNow.AddMinutes(tokenModel.Expires),
                signingCredentials: creds,
                claims: claims
                );
            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
            return accessToken;
        }
        public static LicenseInfo VerifyLicense<T>(T tokenModel, string token) where T : ITokenModel
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenModel.Security)),
                    ValidateIssuer = false, // 生产环境建议开启
                    ValidateAudience = false
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                var jwtToken = (JwtSecurityToken)validatedToken;

                // 提取数据
                return new LicenseInfo
                {
                    StoreId = long.Parse(principal.FindFirst("StoreId")?.Value),
                    UniqueId = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value
                };
            }
            catch
            {
                return null; // 验证失败（码是假的或被篡改）
            }
        }
    }
}
