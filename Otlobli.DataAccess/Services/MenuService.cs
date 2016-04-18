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
            var productRepository = new Repository<Menu,MenuForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Menu, MenuForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Menu, MenuForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public Menu GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Menus.SingleOrDefault(it => it.Id == id);
            }
        }

        public void AddNew(Menu Menu)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Menus.Add(Menu);
                context.SaveChanges();
            }
        }

        public void Update(Menu Menu)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Menus.Attach(Menu);
                context.Entry(Menu).State = EntityState.Modified;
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
