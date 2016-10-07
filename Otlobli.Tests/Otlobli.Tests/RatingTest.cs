using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using NUnit.Framework;
using Otlobli.Model;
using Assert = NUnit.Framework.Assert;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Otlobli.Tests
{
    [TestFixture]
    public class RatingTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Rating_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Rating/Add", new RatingForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Rating_Return_Created()
        {
            var MenuCategory = new MenuCategoryForAdd()
            {
                NameEnglish = "Pizza",
                NameArabic = "بيتزا",
            };
            var responseCat = await HttpClient.PostAsJsonAsync(serverUrl + "MenuCategory/Add", MenuCategory);
            var categories = await GetCallerService.getMenuCategorys();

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
            var responseRes = await HttpClient.PostAsJsonAsync(serverUrl + "Restaurant/Add", restaurant);
            var restaurants = await GetCallerService.getRestaurants();

            var menu = new MenuForAdd()
            {
                NameEnglish = "Pizza",
                NameArabic = "بيتزا",
                CategoryId = categories.First().Id,
                RestaurantId = restaurants.First().Id
            };
            var responseMenu = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Add", menu);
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
            var responseMeal = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", meal);
            var meals = await GetCallerService.getMeals();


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
            var responseUser = await HttpClient.PostAsJsonAsync(serverUrl + "Account/Add", Account);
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
            var responseOrder = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            var orders = await GetCallerService.getOrders();

            var rating = new RatingForAdd()
            {
                Rate = 4,
                Comment = "وجبة طيبة كتيير, والتوصيل سريع",
                OrderId = orders[0].Id,
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Rating/Add", rating);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "Rating/Add", rating);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "Rating/Add", rating);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Ratings_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Rating/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Seach_Ratings_For_Restaurant_Should_Return_Data()
        {
            var items = await GetCallerService.getRestaurants();
            var response = await HttpClient.GetAsync(serverUrl + "Rating/Search?RestaurantId=" + items[2].Id);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Rating_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Rating/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Rating_Should_Return_Data()
        {
            var ress = await GetCallerService.getRatings();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Rating/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Rating_Should_Return_Created()
        {
            var ress = await GetCallerService.getRatings();
            var resToupdate = ress[0];
            resToupdate.Rate = 1;
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Rating/Update", resToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Rating_Should_Return_OK()
        {
            var ress = await GetCallerService.getRatings();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Rating/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }


    }
}
