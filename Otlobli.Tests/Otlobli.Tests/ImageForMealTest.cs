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
    public class ImageForMealTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_ImageForMeal_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForMeal/Add", new ImageForRestaurantForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }


        [Test]
        public async Task Add_Valid_ImageForMeal_ForMeal_Return_Created()
        {
            var response = await AddCallerService.AddValidImageForMeal();
            var response1 = await AddCallerService.AddValidImageForMeal();
            var response2 = await AddCallerService.AddValidImageForMeal();
            
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_ImagesForMeal_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "ImageForMeal/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_ImagesForMeal_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "ImageForMeal/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_ImageForMeal_Should_Return_Data()
        {
            var ress = await GetCallerService.getImageForMeal();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "ImageForMeal/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_ImageForMeal_Should_Return_OK()
        {
            var items = await GetCallerService.getImageForMeal();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForMeal/Delete", new DeleteCriteria() { Id = items[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
