using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class CouponService
    {
        public PagedListResult<CouponForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Coupon,CouponForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Coupon,CouponForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Coupon,CouponForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public Coupon GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Coupons.SingleOrDefault(it => it.Id == getCriteria.Id);
            }
        }

        public void AddNew(Coupon coupon)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Coupons.Add(coupon);
                context.SaveChanges();
            }
        }

        public void Update(Coupon coupon)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Coupons.Attach(coupon);
                context.Entry(coupon).State = EntityState.Modified;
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
