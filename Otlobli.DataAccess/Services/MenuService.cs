using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class MenuService
    {
        public PagedListResult<MenuForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Menu, MenuForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Menu, MenuForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Menu, MenuForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart,
                IncludeProperties = "Restaurant,Category,Meals.Images",
            };

            if (searchCriteria.RestaurantId != Guid.Empty)
                query.AddFilter(menu => menu.Restaurant.Id == searchCriteria.RestaurantId);


            return query;
        }

        public MenuForReturn GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                var menu = context.Menus.Include("Restaurant").Include("Category").Include("Meals").SingleOrDefault(it => it.Id == getCriteria.Id);
                var menuForReturn = getCriteria.Lng == LanguageTypes.En
                    ? AutoMapping.InstanseEnglish.Map<MenuForReturn>(menu)
                    : AutoMapping.InstanseArabic.Map<MenuForReturn>(menu);
                //TODO: return meals also
                return menuForReturn;
            }
        }

        public MenuForReturn AddNew(MenuForAdd MenuForAdd)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToAdd = AutoMapping.DefaultInstanse.Map<Menu>(MenuForAdd);
                context.Menus.Add(itemToAdd);

                var rest = context.Restaurants.Single(r => r.Id == MenuForAdd.RestaurantId);
                rest.Menus.Add(itemToAdd);

                var catg = context.MenuCategories.Single(r => r.Id == MenuForAdd.CategoryId);
                catg.Menus.Add(itemToAdd);

                context.SaveChanges();
                return AutoMapping.DefaultInstanse.Map<MenuForReturn>(itemToAdd);
            }
        }

        public void Update(MenuForReturn menuForReturn)
        {
            using (var context = new ApplicationDbContext())
            {
                var menu = AutoMapping.DefaultInstanse.Map<Menu>(menuForReturn);

                var rest = context.Restaurants.Single(r => r.Id == menuForReturn.RestaurantId);
                menu.Restaurant = rest;
                var catg = context.MenuCategories.First(r => r.NameArabic == menuForReturn.CategoryName
                || r.NameEnglish == menuForReturn.CategoryName);
                menu.Category = catg;

                context.Menus.Attach(menu);
                context.Entry(menu).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public bool DeleteById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToDelete = context.Menus.SingleOrDefault(it => it.Id == id);
                if (itemToDelete == null)
                    return false;
                context.Menus.Remove(itemToDelete);
                context.SaveChanges();
                return true;
            }
        }
    }
}
