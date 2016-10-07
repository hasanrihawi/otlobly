using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using NUnit.Framework;
using Otlobli.Model;
using Assert = NUnit.Framework.Assert;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Otlobli.Tests
{
    [TestFixture]
    public class ImageForRestaurantTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_ImageForRestaurant_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForRestaurant/Add", new ImageForRestaurantForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_ImageForRestaurant_Return_Created()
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

            var items = await GetCallerService.getRestaurants();
            var Image = new ImageForRestaurantForAdd()
            {
                Order = 0,
                Data = ImageHelper.GetImage(),
                RestaurantId = items[0].Id,
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForRestaurant/Add", Image);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForRestaurant/Add", Image);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForRestaurant/Add", Image);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_ImagesForRestaurant_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "ImageForRestaurant/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_ImageForRestaurant_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "ImageForRestaurant/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_ImageForRestaurant_Should_Return_Data()
        {
            var ress = await GetCallerService.getImages();
            if (ress.Count > 0)
            {
                var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "ImageForRestaurant/Get?id=" + ress[0].Id));
                Debug.Print(response.Content.ReadAsStringAsync().Result);
                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            }
            else
                Assert.Fail("no items founded");
        }

        [Test]
        public async Task Delete_Valid_ImageForRestaurant_Should_Return_OK()
        {
            var ress = await GetCallerService.getImages();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForRestaurant/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

    }
}
