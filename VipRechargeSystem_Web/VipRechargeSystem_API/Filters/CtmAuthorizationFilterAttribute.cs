using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using VipRechargeSystem_Common.Consts;

namespace VipRechargeSystem_API.Filters
{
    public class CtmAuthorizationFilterAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            ClaimsIdentity cliam = (ClaimsIdentity)user.Identity;
            foreach (var claim in cliam.Claims)
            {
                if (claim.Type == JwtClaimTypeConsts.STORE_ID)
                {
                    context.HttpContext.Items.Add(JwtClaimTypeConsts.STORE_ID, claim.Value);
                }
            }
        }
    }
}
