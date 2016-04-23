using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class ImageForRestaurantService
    {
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
                var rest = context.Restaurants.SingleOrDefault(r=> r.Id == Image.RestaurantId);
                if (rest != null) rest.Images.Add(AutoMapping.DefaultInstanse.Map<ImageForRestaurant>(Image));
                context.SaveChanges();
            }
        }

        public void Update(ImageForRestaurant Image)
        {
            using (var context = new ApplicationDbContext())
            {
                context.ImagesForRestaurant.Attach(Image);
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
