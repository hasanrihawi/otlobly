using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using NUnit.Framework;
using Otlobli.Model;

namespace Otlobli.Tests
{
    [ExcludeFromCodeCoverage]
    [Category("HelperClass")]
    public class AddCallerService : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        public static async Task<HttpResponseMessage> AddValidUser()
        {
            Random r = new Random();
            var Account = new UserForAdd()
            {
                Email = "h.rihawi" + r.Next(1, 1000) + "@idscan.eu",
                Username = "hasanUser1" + r.Next(1000, 2000),
                FirstName = "hasan" + r.Next(2000, 3000),
                LastName = "rihawi",
                PhoneNumber = "905374841382",
                Password = "REDACTED",
                ConfirmPassword = "REDACTED",
                Image = ImageHelper.GetImage(),
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "Account/Add", Account);
        }

        public static async Task<HttpResponseMessage> AddValidCountry()
        {
            var country = new CountryForAdd()
            {
                NameArabic = "سوريا",
                NameEnglish = "Syria",
            };
            country.Cities.Add(new CityForAdd() { NameArabic = "حلب", NameEnglish = "Aleppo" });
            return await HttpClient.PostAsJsonAsync(serverUrl + "Country/Add", country);
        }

        public static async Task<HttpResponseMessage> AddValidRestaurant()
        {
            var restaurant = new RestaurantForAdd()
            {
                NameArabic = "المطبخ الشرقي",
                NameEnglish = "TurkishRest",
                Country = "Saudi Arabia",
                City = "Riyadh",
                DescriptionEnglish = "a turkish restaurant",
                DescriptionArabic = "مطعم تركي",
                FullAddressEnglish = "mersin yenisehir",
                FullAddressArabic = "مرسين يني شهير",
                PhoneNumber1 = "1565477685",
                PhoneNumber2 = "8756344565",
                Website = "www.has.com",
                Email = "hasan@h.com",
                Logo = ImageHelper.GetImage(),
                StartWorkTime = "8:00",
                EndWorkTime = "20:01",
                MinAmountForFreeDelivery = 25,
                DeliveryFees = 5,
                RestaurantType = "Syrian",
                FoodType = "Fast Food",
                GpsLng = "5346",
                GpsLat = "488",
                IsAvailable = true,
                //IsActive = true,
                IsAcceptingDelivery = true,
                Currency = "TL",
                FeesPaymentType = FeesPaymentTypes.Monthly,
                Fees = 400,

            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "Restaurant/Add", restaurant);
        }

        public static async Task<HttpResponseMessage> AddValidCoupon()
        {
            var responseRes = await AddValidRestaurant();
            var ress = await GetCallerService.getRestaurants();

            var coupon = new CouponForAdd()
            {
                ExpiryDateTime = DateTime.UtcNow.AddDays(10),
                DiscountValue = 10,
                Limit = 50,
                RestaurantId = ress[0].Id,
                MinimumBillValue = 100
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", coupon);
        }

        public static async Task<HttpResponseMessage> AddValidDevice()
        {
            var r = new Random();
            var device = new DeviceForAdd()
            {
                Key = "343" + r.Next(1, 1000),
                DeviceName = "Android43" + r.Next(1, 1000),
                OsType = "Android",
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "Device/Add", device);
        }

        public static async Task<HttpResponseMessage> AddValidFoodType()
        {
            var FoodType = new FoodTypeForAdd()
            {
                NameArabic = "وجبات سريعة",
                NameEnglish = "Fast Food",
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Add", FoodType);
        }

        public static async Task<HttpResponseMessage> AddValidMenuCategory()
        {
            var MenuCategory = new MenuCategoryForAdd()
            {
                NameEnglish = "Pizza",
                NameArabic = "بيتزا",
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "MenuCategory/Add", MenuCategory);
        }

        public static async Task<HttpResponseMessage> AddValidMenu()
        {
            await AddValidMenuCategory();
            var menuCategory = await GetCallerService.getMenuCategorys();

            await AddValidRestaurant();
            var restaurants = await GetCallerService.getRestaurants();

            var menu = new MenuForAdd()
            {
                NameEnglish = "Pizza",
                NameArabic = "بيتزا",
                CategoryId = menuCategory.First().Id,
                RestaurantId = restaurants.First().Id
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Add", menu);
        }

        public static async Task<HttpResponseMessage> AddValidMeal()
        {
            await AddValidMenu();
            var menues = await GetCallerService.getMenues();

            var meal = new MealForAdd()
            {
                NameEnglish = "two person pizza menu",
                NameArabic = "قائمة بيتزا شخصين",
                DescriptionArabic = "جبنة ,سجق ,فطر ,صلصة الطماطم, صلصة حارة",
                DescriptionEnglish = "cheese, tomates",
                Price = 21.5,
                MenuId = menues[0].Id,
                Images = new List<ImageForMealForAdd>()
                {
                    new ImageForMealForAdd()
                    {
                        Order = 0,
                        Data = new byte[1],
                    }
                },
            };

            return await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", meal);
        }

        public static async Task<HttpResponseMessage> AddValidImageForMeal()
        {
            await AddValidMeal();
            var meals = await GetCallerService.getMeals();

            var Image = new ImageForMealForAdd()
            {
                Order = 0,
                Data = ImageHelper.GetImage(),
                MealId = meals[0].Id,
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "ImageForMeal/Add", Image);
        }

        public static async Task<HttpResponseMessage> AddValidImageForRestaurant()
        {
            await AddValidRestaurant();
            var restaurants = await GetCallerService.getRestaurants();

            var Image = new ImageForRestaurantForAdd()
            {
                Order = 0,
                Data = ImageHelper.GetImage(),
                RestaurantId = restaurants[0].Id,
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "ImageForRestaurant/Add", Image);
        }

        public static async Task<HttpResponseMessage> AddValidOrder()
        {
            await AddValidMeal();
            var meals = await GetCallerService.getMeals();

            await AddValidRestaurant();
            var restaurants = await GetCallerService.getRestaurants();

            await AddValidUser();
            var users = await GetCallerService.getUsers();

            var Order = new OrderForAdd()
            {
                PaymentType = PaymentTypes.Cash,
                DeliveryAddress = "مرسين - بوزجو جانت الوطن للكمبيوتر",
                UserId = users[0].Id,
                RestaurantId = restaurants[0].Id,
                FullAddress = "mersin - yenisehir",
                OrderDetails = new List<OrderDetailForAdd>()
                {
                    new OrderDetailForAdd()
                    {
                        MealId = meals[0].Id,
                        Count = 1,
                    },
                    new OrderDetailForAdd()
                    {
                        MealId = meals[1].Id,
                        Count = 2,
                    }
                }
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
        }

        public static async Task<HttpResponseMessage> AddValidOrderDetail()
        {
            await AddValidMeal();
            var meals = await GetCallerService.getMeals();


            await AddValidOrder();
            var orders = await GetCallerService.getOrders();

            var orderDetail = new OrderDetailForAdd()
            {
                Count = 1,
                MealId = meals[0].Id,
                UserNotes = "a very good ",
                OrderId = orders[0].Id,
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "OrderDetail/Add", orderDetail);
        }

        public static async Task<HttpResponseMessage> AddValidRating()
        {
            await AddValidOrder();
            var orders = await GetCallerService.getOrders();

            var rating = new RatingForAdd()
            {
                Rate = 4,
                Comment = "وجبة طيبة كتيير, والتوصيل سريع",
                OrderId = orders[0].Id,
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "Rating/Add", rating);
        }

        public static async Task<HttpResponseMessage> AddValidRestaurantType()
        {
            var RestaurantType = new RestaurantTypeForAdd()
            {
                NameArabic = "سوري",
                NameEnglish = "Syrian",
            };
            return await HttpClient.PostAsJsonAsync(serverUrl + "RestaurantType/Add", RestaurantType);
        }
    }
}
