using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class DeviceService
    {
        public PagedListResult<DeviceForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Device,DeviceForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Device, DeviceForReturn> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Device, DeviceForReturn>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public Device GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Devices.SingleOrDefault(it => it.Id == getCriteria.Id);
            }
        }

        public void AddNew(Device Device)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Devices.Add(Device);
                context.SaveChanges();
            }
        }

        public void Update(Device Device)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Devices.Attach(Device);
                context.Entry(Device).State = EntityState.Modified;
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
