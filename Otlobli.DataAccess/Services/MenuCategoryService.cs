using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class MenuCategoryService
    {
        public PagedListResult<MenuCategoryForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<MenuCategory,MenuCategoryForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<MenuCategory, MenuCategoryForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<MenuCategory, MenuCategoryForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public MenuCategoryForReturn GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return AutoMapping.Instanse.Map<MenuCategoryForReturn>(context.MenuCategories.SingleOrDefault(it => it.Id == id));
            }
        }

        public void AddNew(MenuCategoryForAdd menuCategoryForAdd)
        {
            using (var context = new ApplicationDbContext())
            {
                var menuCat = AutoMapping.Instanse.Map<MenuCategory>(menuCategoryForAdd);
                context.MenuCategories.Add(menuCat);
                context.SaveChanges();
            }
        }

        public void Update(MenuCategoryForReturn menuCategoryForReturn)
        {
            using (var context = new ApplicationDbContext())
            {
                var menuCategory = AutoMapping.Instanse.Map<MenuCategory>(menuCategoryForReturn);
                context.MenuCategories.Attach(menuCategory);
                context.Entry(menuCategory).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public bool DeleteById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToDelete = context.MenuCategories.SingleOrDefault(it => it.Id == id);
                if (itemToDelete == null)
                    return false;
                context.MenuCategories.Remove(itemToDelete);
                context.SaveChanges();
                return true;
            }
        }
    }
}
