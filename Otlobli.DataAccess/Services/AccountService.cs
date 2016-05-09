using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class AccountService
    {
        public void SearchSummury(SearchCriteria searchCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                var users = (from u in context.Users.OrderBy(x => (true))
                             join r in context.Restaurants on u.UserName equals r.CreatedByUser
                             where u.UserName == r.CreatedByUser
                             select u).ToList();

                //var usersQuery = AppUserManager.Users.OrderBy(x => (true));
                //var resultCount = usersQuery.Count();
                //var result = (searchCriteria.DisplayCount > 0)
                //                    ? (usersQuery.Skip(searchCriteria.DisplayStart).Take(searchCriteria.DisplayCount).ToList())
                //                    : (usersQuery.ToList());

                //bool hasNext = (searchCriteria.DisplayStart > 0 || searchCriteria.DisplayCount > 0) && (searchCriteria.DisplayStart + searchCriteria.DisplayCount < resultCount);

                //var mappedResults = new List<UserForReturn>();
                //foreach (var user in result)
                //{
                //    var mappedUser = AutoMapping.DefaultInstanse.Map<UserForReturn>(user);
                //    var roles = AppUserManager.GetRolesAsync(user.Id).Result;
                //    mappedUser.Role = ((roles == null || roles.Count == 0) ? RolesNames.User : roles[0]);
                //    mappedResults.Add(mappedUser);
                //}
            }
        }
    }
}
