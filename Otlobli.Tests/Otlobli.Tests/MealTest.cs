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

namespace Otlobli.Tests
{
    [TestFixture]
    public class MealTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Meal_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", new MealForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Meal_Return_Created()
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
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", meal);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", meal);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", meal);
            var response3 = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", meal);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Meals_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Meal/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Meal_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Meal/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Meal_Should_Return_Data()
        {
            var ress = await GetCallerService.getMeals();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Meal/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Meal_Should_Return_Created()
        {
            var items = await GetCallerService.getMeals();
            var itemToupdate = items[0];
            itemToupdate.NameEnglish = "Pizza Updated";
            //var itemFinal = AutoMapping.Instanse.Map<MealForReturn>(itemToupdate);
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Update", itemToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Not_Valid_Meal_Should_Return_NotFound()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Delete", new DeleteCriteria() { Id = new Guid("F8F56CE2-AB65-4732-B98E-CAED51CD5D00") });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Meal_Should_Return_OK()
        {
            var items = await GetCallerService.getMeals();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Delete", new DeleteCriteria() { Id = items[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
