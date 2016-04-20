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
            var productRepository = new Repository<Meal, MealForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Meal, MealForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Meal, MealForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart,
                IncludeProperties = "Menu",
            };
            return query;
        }

        public MealForReturn GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var Meal = context.Meals.Include("Menu").Include("Images").SingleOrDefault(it => it.Id == id);
                var MealForReturn = AutoMapping.Instanse.Map<MealForReturn>(Meal);
                return MealForReturn;
            }
        }

        public void AddNew(MealForAdd mealForAdd)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToAdd = AutoMapping.Instanse.Map<Meal>(mealForAdd);
                context.Meals.Add(itemToAdd);

                var menu = context.Menus.Single(r => r.Id == mealForAdd.MenuId);
                menu.Meals.Add(itemToAdd);

                context.SaveChanges();
            }
        }

        public void Update(MealForReturn MealForReturn)
        {
            using (var context = new ApplicationDbContext())
            {
                var Meal = AutoMapping.Instanse.Map<Meal>(MealForReturn);

                //var rest = context.Restaurants.Single(r => r.Id == MealForReturn.RestaurantId);
                //Meal.Restaurant = rest;
                //var catg = context.MealCategories.Single(r => r.Id == MealForReturn.CategoryId);
                //Meal.Category = catg;

                context.Meals.Attach(Meal);
                context.Entry(Meal).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public bool DeleteById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToDelete = context.Meals.SingleOrDefault(it => it.Id == id);
                if (itemToDelete == null)
                    return false;
                context.Meals.Remove(itemToDelete);
                context.SaveChanges();
                return true;
            }
        }
    }
}
