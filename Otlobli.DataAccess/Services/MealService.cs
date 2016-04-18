using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class MealService
    {
        public PagedListResult<MealForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Meal,MealForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Meal, MealForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Meal, MealForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public Meal GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Meals.SingleOrDefault(it => it.Id == id);
            }
        }

        public void AddNew(Meal Meal)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Meals.Add(Meal);
                context.SaveChanges();
            }
        }

        public void Update(Meal Meal)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Meals.Attach(Meal);
                context.Entry(Meal).State = EntityState.Modified;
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
