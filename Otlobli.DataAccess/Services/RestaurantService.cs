using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class RestaurantService
    {
        public PagedListResult<Restaurant> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Restaurant>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Restaurant> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            if (searchCriteria == null)
                return null;
            var query = new SearchQuery<Restaurant>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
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
                    || restaurant.Description.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.Email.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.FoodType.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.FullAddress.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.NameArabic.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.PhoneNumber1.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.PhoneNumber2.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.RestaurantType.ToLower().Contains(searchCriteria.AnyWhere.ToLower())
                    || restaurant.Website.ToLower().Contains(searchCriteria.AnyWhere.ToLower()));
            }
            return query;
        }

        public PagedListResult<RestaurantForReturnSummary> SearchSummary(SearchCriteria searchCriteria)
        {
            var pagedListResult = Search(searchCriteria);
            var sumuries = pagedListResult.Entities
                .Select(e => AutoMapping.Instanse.Map<RestaurantForReturnSummary>(e));
            return new PagedListResult<RestaurantForReturnSummary>()
            {
                Count = pagedListResult.Count,
                HasNext = pagedListResult.HasNext,
                HasPrevious = pagedListResult.HasPrevious,
                Entities = sumuries.ToList()
            };
        }

        public Restaurant GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Restaurants.SingleOrDefault(it => it.Id == id);
            }
        }

        public RestaurantForReturnSummary GetSummaryById(Guid id)
        {
            return AutoMapping.Instanse.Map<RestaurantForReturnSummary>(GetById(id));
        }

        public void AddNew(Restaurant restaurant)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Restaurants.Add(restaurant);
                context.SaveChanges();
            }
        }

        public void Update(Restaurant restaurant)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Restaurants.Attach(restaurant);
                context.Entry(restaurant).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToDelete = context.Restaurants.SingleOrDefault(it => it.Id == id);
                context.Restaurants.Remove(itemToDelete);
                context.SaveChanges();
            }
        }
    }
}
