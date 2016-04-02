using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using Otlobli.Authentication;
using Otlobli.Model;

namespace Otlobli.Infrastructure
{
    public class CustomOAuthProvider : OAuthAuthorizationServerProvider
    {
        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
            return Task.FromResult<object>(null);
        }

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] {"*"});
            var userManager = context.OwinContext.GetUserManager<UserManager>();
            User user = await userManager.FindAsync(context.UserName, context.Password);
            if (user == null)
            {
                context.SetError("invalid_grant", "The user name or password is incorrect.");
                return;
            }
            if (!user.EmailConfirmed)
            {
                context.SetError("invalid_grant", "User did not confirm email.");
                return;
            }
            ClaimsIdentity oAuthIdentity = await user.GenerateUserIdentityAsync(userManager, "JWT");
            //oAuthIdentity.AddClaims(ExtendedClaimsProvider.GetClaims(user));
            //oAuthIdentity.AddClaims(RolesFromClaims.CreateRolesBasedOnClaims(oAuthIdentity));
            var ticket = new AuthenticationTicket(oAuthIdentity, null);
            context.Validated(ticket);
        }

        //public static class ExtendedClaimsProvider
        //{
        //    public static IEnumerable<Claim> GetClaims(User user)
        //    {
        //        List<Claim> claims = new List<Claim>();
        //        var daysInWork = (DateTime.Now.Date - user.JoinDate).TotalDays;
        //        if (daysInWork > 90)
        //            claims.Add(CreateClaim("FTE", "1"));
        //        else
        //            claims.Add(CreateClaim("FTE", "0"));
        //        return claims;
        //    }

        //    public static Claim CreateClaim(string type, string value)
        //    {
        //        return new Claim(type, value, ClaimValueTypes.String);
        //    }
        //}

        //public class RolesFromClaims
        //{
        //    public static IEnumerable<Claim> CreateRolesBasedOnClaims(ClaimsIdentity identity)
        //    {
        //        List<Claim> claims = new List<Claim>();

        //        if (identity.HasClaim(c => c.Type == "FTE" && c.Value == "1") &&
        //            identity.HasClaim(ClaimTypes.Role, "Admin"))
        //        {
        //            claims.Add(new Claim(ClaimTypes.Role, "IncidentResolvers"));
        //        }

        //        return claims;
        //    }
        //}
    }
}