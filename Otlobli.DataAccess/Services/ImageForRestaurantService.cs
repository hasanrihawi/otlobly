using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class ImageForRestaurantService
    {
        public PagedListResult<ImageForRestaurantForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria<ImageForRestaurantForReturn>(searchCriteria);
            var productRepository = new Repository<ImageForRestaurant, ImageForRestaurantForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<ImageForRestaurant, T> getQueryFromSearchCriteria<T>(SearchCriteria searchCriteria)
        {
            if (searchCriteria == null)
                return null;
            var query = new SearchQuery<ImageForRestaurant, T>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart,
                LanguageFilter = searchCriteria.Lng,
            };
            return query;
        }

        public ImageForRestaurant GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.ImagesForRestaurant.SingleOrDefault(it => it.Id == getCriteria.Id);
            }
        }

        public void AddForRestaurant(ImageForRestaurantForAdd Image)
        {
            using (var context = new ApplicationDbContext())
            {
                var rest = context.Restaurants.Single(r=> r.Id == Image.RestaurantId);
                if (rest != null) rest.Images.Add(AutoMapping.DefaultInstanse.Map<ImageForRestaurant>(Image));
                context.SaveChanges();
            }
        }

        public void DeleteById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToDelete = context.ImagesForRestaurant.Single(it => it.Id == id);
                context.ImagesForRestaurant.Remove(itemToDelete);
                context.SaveChanges();
            }
        }
    }
}
