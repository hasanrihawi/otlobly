using Otlobli.Authentication;
using Otlobli.Model;

namespace Otlobli.Infrastructure
{
    public static class UserMappingExtenstions
    {
        public static UserReturnModel GetUserReturnModel(this User user, UserManager appUserManager)
        {
            return new UserReturnModel
            {
                Id = user.Id.ToString(),
                UserName = user.UserName,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                JoinDate = user.CreatedDateTime,
                Roles = appUserManager.GetRolesAsync(user.Id).Result,
            };
        }
    }
}