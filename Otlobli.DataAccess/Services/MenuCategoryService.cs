using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class MenuCategoryService
    {
        public PagedListResult<MealForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<MenuCategory,MealForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<MenuCategory, MealForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<MenuCategory, MealForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public MenuCategory GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.MenuCategories.SingleOrDefault(it => it.Id == id);
            }
        }

        public void AddNew(MenuCategory MenuCategory)
        {
            using (var context = new ApplicationDbContext())
            {
                context.MenuCategories.Add(MenuCategory);
                context.SaveChanges();
            }
        }

        public void Update(MenuCategory MenuCategory)
        {
            using (var context = new ApplicationDbContext())
            {
                context.MenuCategories.Attach(MenuCategory);
                context.Entry(MenuCategory).State = EntityState.Modified;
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
