using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class RatingService
    {
        public PagedListResult<RatingForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Rating,RatingForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Rating, RatingForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Rating, RatingForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public Rating GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Ratings.SingleOrDefault(it => it.Id == getCriteria.Id);
            }
        }

        public void AddNew(Rating Rating)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Ratings.Add(Rating);
                context.SaveChanges();
            }
        }

        public void Update(Rating Rating)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Ratings.Attach(Rating);
                context.Entry(Rating).State = EntityState.Modified;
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
