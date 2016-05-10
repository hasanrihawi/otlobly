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
        //public PagedListResult<UserForReturnSummary> SearchSummury(SearchCriteria searchCriteria)
        //{
        //    using (var context = new ApplicationDbContext())
        //    {
        //        var query = new SearchQuery<User>
        //        {
        //            Take = searchCriteria.DisplayCount,
        //            Skip = searchCriteria.DisplayStart
        //        };

        //        var users1 = (from u in context.Users
        //                      join r in context.Restaurants
        //                      on u.UserName equals r.CreatedByUser into g
        //                      select g).ToList();

        //        IQueryable<User> users;

        //        if (!string.IsNullOrWhiteSpace(searchCriteria.CreatedByUser))
        //        {
        //            var usersRes = (from u in context.Users
        //                     join r in context.Restaurants
        //                     on u.UserName equals r.CreatedByUser into g
        //                     select g).ToList();
        //            users = usersRes.Select(x => mapResult(x));
        //        }
        //        else
        //            users = context.Users.OrderBy(x => (true));

        //        var productRepository = new Repository<User, UserForReturnSummary>();
        //        return productRepository.Search(query, users);
        //    }
        //}

        //private User mapResult(Restaurant x)
        //{
        //    return AutoMapping.DefaultInstanse.Map<User>(x);
        //}
    }
}
