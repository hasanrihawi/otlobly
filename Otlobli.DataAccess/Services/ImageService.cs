using System;
using System.Data.Entity;
using System.Linq;
using AutoMapper;
using Otlobli.Model;

namespace Otlobli.DataAccess
{
    public class ImageService
    {
        public Image GetById(Guid id)
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Images.SingleOrDefault(it => it.Id == id);
            }
        }

        public void AddForRestaurant(ImageForRestaurantForAdd Image)
        {
            using (var context = new ApplicationDbContext())
            {
                var rest = context.Restaurants.SingleOrDefault(r=> r.Id == Image.RestaurantId);
                if (rest != null) rest.Images.Add(AutoMapping.Instanse.Map<Image>(Image));
                context.SaveChanges();
            }
        }

        public void AddForMeal(ImageForMealForAdd Image)
        {
            using (var context = new ApplicationDbContext())
            {
                var rest = context.Restaurants.SingleOrDefault(r => r.Id == Image.RestaurantId);
                if (rest != null) rest.Images.Add(AutoMapping.Instanse.Map<Image>(Image));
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
