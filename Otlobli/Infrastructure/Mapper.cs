using Otlobli.Authentication;
using Otlobli.Model;

namespace Otlobli.Infrastructure
{
    public class Mapper
    {
        //private UrlHelper _UrlHelper;
        private readonly UserManager appUserManager;

        public Mapper(UserManager appUserManager)
        {
            //_UrlHelper = new UrlHelper(Request);
            this.appUserManager = appUserManager;
        }

        public UserReturnModel Create(User appUser)
        {
            return new UserReturnModel
            {
                //Url = _UrlHelper.Link("GetUserById", new { id = appUser.Id }),
                Id = appUser.Id.ToString(),
                UserName = appUser.UserName,
                FullName = $"{appUser.FirstName} {appUser.LastName}",
                Email = appUser.Email,
                EmailConfirmed = appUser.EmailConfirmed,
                JoinDate = appUser.CreatedDateTime,
                Roles = appUserManager.GetRolesAsync(appUser.Id).Result,
                Claims = appUserManager.GetClaimsAsync(appUser.Id).Result
            };
        }

        public RoleReturnModel Create(Role appRole)
        {
            return new RoleReturnModel
            {
                //Url = _UrlHelper.Link("GetRoleById", new { id = appRole.Id }),
                Id = appRole.Id.ToString(),
                Name = appRole.Name
            };
        }
    }
}