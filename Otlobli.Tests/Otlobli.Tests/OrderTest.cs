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
    public class OrderTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Order_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", new Order());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Order_Return_Created()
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
            var responseRes = await HttpClient.PostAsJsonAsync(serverUrl + "Restaurant/Add", restaurant);
            var restaurants = await GetCallerService.getRestaurants();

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


            var MenuCategory = new MenuCategoryForAdd()
            {
                NameEnglish = "Pizza",
                NameArabic = "بيتزا",
            };
            var responseCat = await HttpClient.PostAsJsonAsync(serverUrl + "MenuCategory/Add", MenuCategory);
            var categories = await GetCallerService.getMenuCategorys();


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
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Order_With_valid_Coupon_Return_Created()
        {
            var ress = await GetCallerService.getRestaurants();
            var coupons = await GetCallerService.getCoupons();
            var users = await GetCallerService.getUsers();
            var meals = await GetCallerService.getMeals();
            var Order = new OrderForAdd()
            {
                PaymentType = PaymentTypes.Cash,
                DeliveryAddress = "مرسين - بوزجو جانت الوطن للكمبيوتر",
                UserId = users[0].Id,
                RestaurantId = ress[0].Id,
                FullAddress = "mersin - yenisehir",
                DeliveryFees = 5,
                CouponCode = (coupons.FirstOrDefault(x => x.RestaurantId == ress[0].Id)?? new CouponForReturn()).Code,
                OrderLocation = "34234, 234324",
                OrderDetails = new List<OrderDetailForAdd>()
                {
                    new OrderDetailForAdd()
                    {
                        MealId = meals[0].Id,
                        Count = 5,
                        UserNotes = "بدون مخلل لو سمحت",
                    },
                    new OrderDetailForAdd()
                    {
                        MealId = meals[1].Id,
                        Count = 4,
                        UserNotes = "بدون مخلل لو سمحت",
                    },
                }
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Order_With_Un_Valid_Coupon_Return_Bad_Request()
        {
            var ress = await GetCallerService.getRestaurants();
            var coupons = await GetCallerService.getCoupons();
            var users = await GetCallerService.getUsers();
            var meals = await GetCallerService.getMeals();
            var Order = new OrderForAdd()
            {
                PaymentType = PaymentTypes.Cash,
                DeliveryAddress = "مرسين - بوزجو جانت الوطن للكمبيوتر",
                UserId = users[0].Id,
                RestaurantId = ress[0].Id,
                FullAddress = "mersin - yenisehir",
                CouponCode = "unvalid",
                OrderDetails = new List<OrderDetailForAdd>()
                {
                    new OrderDetailForAdd()
                    {
                        MealId = meals[0].Id,
                        Count = 5,
                        UserNotes = "بدون مخلل لو سمحت",
                    },
                    new OrderDetailForAdd()
                    {
                        MealId = meals[1].Id,
                        Count = 4,
                        UserNotes = "بدون مخلل لو سمحت",
                    },
                }
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Add", Order);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Seach_Orders_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Order/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Seach_Orders_In_Last_Hour_Should_Return_Results()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Order/Search?SpecificPeriodValue=1");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Order_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Order/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Order_Should_Return_Data()
        {
            var ress = await GetCallerService.getOrders();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Order/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Order_Should_Return_Created()
        {
            var orders = await GetCallerService.getOrders();
            var ordToupdate = orders[0];
            ordToupdate.ConfirmDateTime = DateTime.UtcNow;
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Update", ordToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Update_Status_Valid_Order_Should_Return_Created()
        {
            var orders = await GetCallerService.getOrders();
            var ord = new OrderForReturnSummary()
            {
                Id = orders[0].Id,
                State = OrderStates.Confirmed
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Order/UpdateStatus", ord);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Order_Should_Return_OK()
        {
            var ress = await GetCallerService.getOrders();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Order/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
