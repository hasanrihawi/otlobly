using System;
using System.Data.Entity;
using System.Linq;
using System.Management.Instrumentation;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class RestaurantService
    {
        public PagedListResult<RestaurantForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria<RestaurantForReturn>(searchCriteria);
            var productRepository = new Repository<Restaurant, RestaurantForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Restaurant,T> getQueryFromSearchCriteria<T>(SearchCriteria searchCriteria)
        {
            if (searchCriteria == null)
                return null;
            var query = new SearchQuery<Restaurant, T>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart,
                LanguageFilter = searchCriteria.Lng,
            };

            if (searchCriteria.DateTimeRangeMin.HasValue)
                query.AddFilter(restaurant => restaurant.CreatedDateTime > searchCriteria.DateTimeRangeMin.Value);

            if (searchCriteria.DateTimeRangeMax.HasValue)
                query.AddFilter(restaurant => restaurant.CreatedDateTime < searchCriteria.DateTimeRangeMax.Value);

            if (searchCriteria.PriceRangeMin.HasValue)
                query.AddFilter(restaurant => restaurant.DeliveryFees > searchCriteria.PriceRangeMin.Value);

            if (searchCriteria.PriceRangeMax.HasValue)
                query.AddFilter(restaurant => restaurant.DeliveryFees < searchCriteria.PriceRangeMax.Value);

            if (!string.IsNullOrWhiteSpace(searchCriteria.AnyWhere))
            {
                query.AddFilter(restaurant =>
                    restaurant.NameEnglish.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.Country.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.CreatedByUser.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.DescriptionArabic.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.DescriptionEnglish.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.Email.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.FoodTypeArabic.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.FoodTypeEnglish.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.FullAddressArabic.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.FullAddressEnglish.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.NameArabic.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.PhoneNumber1.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.PhoneNumber2.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.RestaurantTypeArabic.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.RestaurantTypeEnglish.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.Website.ToLower().Contains(searchCriteria.AnyWhere.ToLower()));
            }
            return query;
        }

        public PagedListResult<RestaurantForReturnSummary> SearchSummary(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria<RestaurantForReturnSummary>(searchCriteria);
            var productRepository = new Repository<Restaurant, RestaurantForReturnSummary>();
            return productRepository.Search(query);
            //var pagedListResult = Search(searchCriteria);
            //var sumuries = pagedListResult.Entities
            //    .Select(e => AutoMapping.Instanse.Map<RestaurantForReturnSummary>(e));
            //return new PagedListResult<RestaurantForReturnSummary>()
            //{
            //    Count = pagedListResult.Count,
            //    HasNext = pagedListResult.HasNext,
            //    HasPrevious = pagedListResult.HasPrevious,
            //    Entities = sumuries.ToList()
            //};
        }

        public RestaurantForReturn GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                var item = context.Restaurants.Include("Images").SingleOrDefault(it => it.Id == getCriteria.Id);
                return getCriteria.Lng == LanguageTypes.En
                    ? AutoMapping.InstanseEnglish.Map<RestaurantForReturn>(item)
                    : AutoMapping.InstanseArabic.Map<RestaurantForReturn>(item);
            }
        }      

        public RestaurantForReturnSummary GetSummaryById(GetCriteria getCriteria)
        {
            var item = GetById(getCriteria);
            return getCriteria.Lng == LanguageTypes.En
                ? AutoMapping.InstanseEnglish.Map<RestaurantForReturnSummary>(item)
                : AutoMapping.InstanseArabic.Map<RestaurantForReturnSummary>(item);
        }

        public RestaurantForReturn AddNew(RestaurantForAdd restaurant)
        {
            using (var context = new ApplicationDbContext())
            {
                var rest = AutoMapping.DefaultInstanse.Map<Restaurant>(restaurant);
                context.Restaurants.Add(rest);
                context.SaveChanges();
                return AutoMapping.DefaultInstanse.Map<RestaurantForReturn>(rest);
            }
        }

        public void Update(RestaurantForReturn restaurant)
        {
            using (var context = new ApplicationDbContext())
            {
                var newRest = AutoMapping.DefaultInstanse.Map<Restaurant>(restaurant);
                context.Restaurants.Attach(newRest);
                context.Entry(newRest).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public bool DeleteById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToDelete = context.Restaurants.SingleOrDefault(it => it.Id == id);
                if (itemToDelete == null)
                    return false;
                context.Restaurants.Remove(itemToDelete);
                context.SaveChanges();
                return true;
            }
        }

        public void AssignAdmin(RestaurantUserForAdd resUserForAdd)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToUpdate = context.Restaurants.Single(it => it.Id == resUserForAdd.ResturantId);
                var user = context.Users.Include("Roles").Single(it => it.Email == resUserForAdd.UserEmail);

                var currentRoles = context.Roles.ToList();
                var newRole = currentRoles.Single(x => x.Name == resUserForAdd.Role);

                user.Roles.Clear();
                user.Roles.Add(new UserRole()
                {
                    UserId = user.Id,
                    RoleId = newRole.Id,
                });
                itemToUpdate.Managers.Add(user);
                context.SaveChanges();
            }
        }

        public void RemoveAdmin(RestaurantUserForRemove resUserForRemove)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToUpdate = context.Restaurants.Single(it => it.Id == resUserForRemove.ResturantId);
                var user = context.Users.Single(it => it.Email == resUserForRemove.UserEmail);

                //var currentRoles = context.Roles.ToList();
                //var userRole = currentRoles.Single(x => x.Name == RolesNames.User);
                //var websiteAdminRole = currentRoles.Single(x => x.Name == RolesNames.WebsiteAdmin);
                //var websiteManagerRole = currentRoles.Single(x => x.Name == RolesNames.WebsiteManager);
                //var restaurantAdminRole = currentRoles.Single(x => x.Name == RolesNames.RestaurantAdmin);

                //var userAdminC = context.Restaurants.Include("Managers").Where(r => r.Managers.)

                //if (user.Roles.All(r => r.RoleId != websiteAdminRole.Id 
                //                || r.RoleId != websiteManagerRole.Id
                //                || r.RoleId != restaurantAdminRole.Id))
                //{
                //    user.Roles.Clear();
                //    user.Roles.Add(new UserRole()
                //    {
                //        UserId = user.Id,
                //        RoleId = userRole.Id,
                //    });
                //}

                itemToUpdate.Managers.Remove(user);
                context.SaveChanges();
            }
        }
    }
}
