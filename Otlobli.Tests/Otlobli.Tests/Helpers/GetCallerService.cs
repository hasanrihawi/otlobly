using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using Otlobli.Model;

namespace Otlobli.Tests
{
    [ExcludeFromCodeCoverage]
    [Category("HelperClass")]
    public class GetCallerService : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        public static async Task<List<OrderDetailForReturn>> getOrderDetails()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "OrderDetail/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            return JsonConvert.DeserializeObject<List<OrderDetailForReturn>>(jsonResponse.result.ToString());
        }

        public static async Task<List<MealForReturn>> getMeals()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Meal/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<MealForReturn> summaries = JsonConvert.DeserializeObject<List<MealForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<OrderForReturn>> getOrders()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Order/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<OrderForReturn> summaries = JsonConvert.DeserializeObject<List<OrderForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<RestaurantForReturn>> getRestaurants()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Restaurant/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<RestaurantForReturn> summaries = JsonConvert.DeserializeObject<List<RestaurantForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<MenuCategoryForReturn>> getMenuCategorys()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "MenuCategory/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<MenuCategoryForReturn> summaries = JsonConvert.DeserializeObject<List<MenuCategoryForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<MenuForReturn>> getMenues()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Menu/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<MenuForReturn> summaries = JsonConvert.DeserializeObject<List<MenuForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<UserForReturn>> getUsers()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Account/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<UserForReturn> summaries = JsonConvert.DeserializeObject<List<UserForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<CountryForReturn>> getCountrys()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Country/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<CountryForReturn> summaries = JsonConvert.DeserializeObject<List<CountryForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<CouponForReturn>> getCoupons()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Coupon/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<CouponForReturn> summaries = JsonConvert.DeserializeObject<List<CouponForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public  static async Task<List<DeviceForReturn>> getDevices()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Device/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            var summaries = JsonConvert.DeserializeObject<List<DeviceForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<FoodTypeForReturn>> getFoodTypes()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "FoodType/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<FoodTypeForReturn> summaries = JsonConvert.DeserializeObject<List<FoodTypeForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<ImageForMeal>> getImageForMeal()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "ImageForMeal/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<ImageForMeal> summaries = JsonConvert.DeserializeObject<List<ImageForMeal>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<ImageForRestaurant>> getImageForRestaurant()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "ImageForRestaurant/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<ImageForRestaurant> summaries = JsonConvert.DeserializeObject<List<ImageForRestaurant>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<MenuForReturn>> getMenus()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Menu/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<MenuForReturn> summaries = JsonConvert.DeserializeObject<List<MenuForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }


        public static async Task<List<RatingForReturn>> getRatings()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Rating/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<RatingForReturn> summaries = JsonConvert.DeserializeObject<List<RatingForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<RestaurantTypeForReturn>> getRestaurantTypes()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "RestaurantType/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<RestaurantTypeForReturn> summaries = JsonConvert.DeserializeObject<List<RestaurantTypeForReturn>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<Setting>> getSettings()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Setting/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<Setting> summaries = JsonConvert.DeserializeObject<List<Setting>>(jsonResponse.result.ToString());
            return summaries;
        }

        public static async Task<List<WebsiteInfo>> getWebsiteInfos()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "WebsiteInfo/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<WebsiteInfo> summaries = JsonConvert.DeserializeObject<List<WebsiteInfo>>(jsonResponse.result.ToString());
            return summaries;
        }
    }
}
