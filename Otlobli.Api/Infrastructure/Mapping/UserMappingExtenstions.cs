using System;
using Otlobli.Authentication;
using Otlobli.Model;

namespace Otlobli.Infrastructure
{
    public static class UserMappingExtenstions
    {
        public static UserForReturnSummary GetUserForReturn(this User user, UserManager appUserManager)
        {
            return new UserForReturnSummary
            {
                Id = user.Id.ToString(),
                UserName = user.UserName,
                FullName = String.Format("{0} {1}", user.FirstName, user.LastName),
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                JoinDate = user.CreatedDateTime,
                Roles = appUserManager.GetRolesAsync(user.Id).Result,
            };
        }
    }
}