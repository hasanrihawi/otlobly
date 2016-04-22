using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class OrderService
    {
        public PagedListResult<OrderForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Order,OrderForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Order, OrderForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Order, OrderForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public Order GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Orders.SingleOrDefault(it => it.Id == getCriteria.Id);
            }
        }

        public void AddNew(Order Order)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Orders.Add(Order);
                context.SaveChanges();
            }
        }

        public void Update(Order Order)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Orders.Attach(Order);
                context.Entry(Order).State = EntityState.Modified;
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
