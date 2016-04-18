using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using NUnit.Framework;
using Otlobli.Model;
using Assert = NUnit.Framework.Assert;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Otlobli.Tests
{
    [TestFixture]
    public class ImageTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async void Add_UnValid_Image_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Image/Add", new ImageForRestaurantForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

            //Assert.NotNull(response);
            //    var result = response.Result.StatusCode;
            //    var result2 = await response.Result.Content.ReadAsAsync<dynamic>();
            //    Console.WriteLine((object)result2);

            //var body = response.Content.ReadAsStringAsync().Result;
            //Assert.That(body, Is.StringContaining("5"));
            //Assert.That(response.IsSuccessStatusCode, Is.False);
            //Assert.That(body, Is.StringContaining("The request is invalid."));
        }

        [Test]
        public async void Add_Valid_Image_ForRestaurant_Return_Created()
        {
            var Image = new ImageForRestaurantForAdd()
            {
                Order = 0,
                Data = new byte[1],
                RestaurantId = Guid.Parse("66e262a9-14ab-4809-949c-a66492f15ee4")
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Image/AddForRestaurant", Image);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async void Add_Valid_Image_ForMeal_Return_Created()
        {
            var Image = new ImageForRestaurantForAdd()
            {
                Order = 0,
                Data = new byte[1],
                RestaurantId = Guid.Parse("66e262a9-14ab-4809-949c-a66492f15ee4")
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Image/AddForMeal", Image);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async void Seach_Images_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Image/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void Seach_Summary_Images_Should_Return_All_Summaries()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Image/SearchSummary");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void GetByID_Not_Valid_Image_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Image/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async void GetByID_Valid_Image_Should_Return_Data()
        {
            var ress = await getImages();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Image/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void Update_Valid_Image_Should_Return_Created()
        {
            var ress = await getImages();
            var resToupdate = ress[0];
            //resToupdate.Key = "KeyUpdated";
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Image/Update",resToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async void Delete_Valid_Image_Should_Return_OK()
        {
            var ress = await getImages();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Image/Delete", ress[0].Id.ToString());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        private async Task<List<Image>> getImages()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Image/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<Image> summaries = JsonConvert.DeserializeObject<List<Image>>(jsonResponse.result.ToString());
            return summaries;
        }
    }
}
