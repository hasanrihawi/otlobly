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
            });
            Instanse = MapperConfigurationInstanse.CreateMapper();
        }

    }
}
