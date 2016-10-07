using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using NUnit.Framework;
using Otlobli.Model;
using Assert = NUnit.Framework.Assert;
using System.Threading.Tasks;

namespace Otlobli.Tests
{
    [TestFixture]
    public class CouponTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Coupon_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", new CouponForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Coupon_Return_Created()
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
            var ress = await GetCallerService.getRestaurants();
            var coupon = new CouponForAdd()
            {
                ExpiryDateTime = DateTime.UtcNow.AddDays(10),
                DiscountValue = 10,
                Limit = 50,
                RestaurantId = ress[0].Id,
                MinimumBillValue = 100
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", coupon);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", coupon);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", coupon);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Coupons_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Coupon/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Coupon_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Coupon/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Coupon_Should_Return_Data()
        {
            var ress = await GetCallerService.getCoupons();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Coupon/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Check_Un_Valid_Coupon_Should_Return_BadRequest()
        {
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Coupon/CheckValidity?CouponCode=o23jjh"));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Coupon_Should_Return_Created()
        {
            var coupons = await GetCallerService.getCoupons();
            var couponToupdate = coupons[0];
            couponToupdate.HitsCount = 3;
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Update", couponToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Coupon_Should_Return_OK()
        {
            var ress = await GetCallerService.getCoupons();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }



    }
}
