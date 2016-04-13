using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class WebsiteInformationService
    {
        public PagedListResult<WebsiteInformation> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<WebsiteInformation>();
            return productRepository.Search(query);
        }

        private static SearchQuery<WebsiteInformation> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<WebsiteInformation>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public WebsiteInformation GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.WebsiteInformations.SingleOrDefault(it => it.Id == id);
            }
        }

        public void AddNew(WebsiteInformation WebsiteInformation)
        {
            using (var context = new ApplicationDbContext())
            {
                context.WebsiteInformations.Add(WebsiteInformation);
                context.SaveChanges();
            }
        }

        public void Update(WebsiteInformation WebsiteInformation)
        {
            using (var context = new ApplicationDbContext())
            {
                context.WebsiteInformations.Attach(WebsiteInformation);
                context.Entry(WebsiteInformation).State = EntityState.Modified;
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
