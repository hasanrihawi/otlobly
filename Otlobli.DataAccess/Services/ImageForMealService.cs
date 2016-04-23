using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class ImageForMealService
    {
        public PagedListResult<ImageForMealForReturn> Search(SearchCriteria searchCriteria)
        {
            var query = getQueryFromSearchCriteria<ImageForMealForReturn>(searchCriteria);
            var productRepository = new Repository<ImageForMeal, ImageForMealForReturn>();
            return productRepository.Search(query);
        }

        private static SearchQuery<ImageForMeal, T> getQueryFromSearchCriteria<T>(SearchCriteria searchCriteria)
        {
            if (searchCriteria == null)
                return null;
            var query = new SearchQuery<ImageForMeal, T>
            {
                Take = searchCriteria.DisplayCount,
                Skip = searchCriteria.DisplayStart,
                LanguageFilter = searchCriteria.Lng,
            };
            return query;
        }


        public ImageForMeal GetById(GetCriteria getCriteria)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.ImagesForMeal.SingleOrDefault(it => it.Id == getCriteria.Id);
            }
        }

        public void AddForMeal(ImageForMealForAdd Image)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemParent = context.Meals.SingleOrDefault(r => r.Id == Image.MealId);
                if (itemParent != null) itemParent.Images.Add(AutoMapping.DefaultInstanse.Map<ImageForMeal>(Image));
                context.SaveChanges();
            }
        }

        public void Update(ImageForMeal Image)
        {
            using (var context = new ApplicationDbContext())
            {
                context.ImagesForMeal.Attach(Image);
                context.Entry(Image).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                var itemToDelete = context.ImagesForMeal.SingleOrDefault(it => it.Id == id);
                context.ImagesForMeal.Remove(itemToDelete);
                context.SaveChanges();
            }
        }
    }
}
