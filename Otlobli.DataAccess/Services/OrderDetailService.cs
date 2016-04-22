using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class OrderDetailService
    {
        public PagedListResult<OrderDetailForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<OrderDetail,OrderDetailForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<OrderDetail, OrderDetailForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<OrderDetail, OrderDetailForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public OrderDetail GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.OrderDetails.SingleOrDefault(it => it.Id == getCriteria.Id);
            }
        }

        public void AddNew(OrderDetail OrderDetail)
        {
            using (var context = new ApplicationDbContext())
            {
                context.OrderDetails.Add(OrderDetail);
                context.SaveChanges();
            }
        }

        public void Update(OrderDetail OrderDetail)
        {
            using (var context = new ApplicationDbContext())
            {
                context.OrderDetails.Attach(OrderDetail);
                context.Entry(OrderDetail).State = EntityState.Modified;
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
