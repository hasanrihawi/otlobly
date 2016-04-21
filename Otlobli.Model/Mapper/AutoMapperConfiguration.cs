using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace Otlobli.Model
{
    public static class AutoMapping
    {
        private static MapperConfiguration MapperConfigurationInstanse;
        public static IMapper Instanse { get; private set; }

        public static void Configure()
        {
            MapperConfigurationInstanse = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Restaurant, RestaurantForReturn>();
                cfg.CreateMap<Restaurant, RestaurantForReturnSummary>();
                cfg.CreateMap<RestaurantForAdd, Restaurant>();
                cfg.CreateMap<RestaurantForReturn, Restaurant>();
                cfg.CreateMap<Restaurant, RestaurantForReturn>();

                cfg.CreateMap<ImageForRestaurantForAdd, ImageForRestaurant>();
                cfg.CreateMap<ImageForMealForAdd, ImageForRestaurant>();

                cfg.CreateMap<ImageForMeal, ImageForMealForReturn>();
                cfg.CreateMap<ImageForMeal, ImageForRestaurantForReturn>();


                cfg.CreateMap<MenuCategoryForAdd, MenuCategory>();
                cfg.CreateMap<MenuCategoryForReturn, MenuCategory>();
                cfg.CreateMap<MenuCategory, MenuCategoryForReturn>();

                cfg.CreateMap<MenuForAdd, Menu>();
                cfg.CreateMap<MenuForReturn, Menu>();
                cfg.CreateMap<Menu, MenuForReturn>()
                .ForMember(d => d.CategoryId, y => y.MapFrom(s => s.Category.Id))
                .ForMember(d => d.RestaurantId, y => y.MapFrom(s => s.Restaurant.Id));

                cfg.CreateMap<MealForAdd, Meal>();
                cfg.CreateMap<MealForReturn, Meal>();
                cfg.CreateMap<Meal, MealForReturn>()
                .ForMember(d => d.MenuId, y => y.MapFrom(s => s.Menu.Id));

            });
            Instanse = MapperConfigurationInstanse.CreateMapper();
        }

    }
}
