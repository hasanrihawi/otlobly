using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class ImageService
    {
        public PagedListResult<Image> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria(searchCriteria);
            var productRepository = new Repository<Image>();
            return productRepository.Search(query);
        }

        private static SearchQuery<Image> getQueryFromSearchCriteria(SearchCriteria searchCriteria)
        {
            var query = new SearchQuery<Image>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart
            };


            return query;
        }

        public Image GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Images.SingleOrDefault(it => it.Id == id);
            }
        }

        public void AddNew(Image Image)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Images.Add(Image);
                context.SaveChanges();
            }
        }

        public void Update(Image Image)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Images.Attach(Image);
                context.Entry(Image).State = EntityState.Modified;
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
