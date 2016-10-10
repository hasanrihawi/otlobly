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
            var response = await AddCallerService.AddValidImageForRestaurant();
            var response1 = await AddCallerService.AddValidImageForRestaurant();
            var response2 = await AddCallerService.AddValidImageForRestaurant();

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
            var ress = await GetCallerService.getImageForRestaurant();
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
            var ress = await GetCallerService.getImageForRestaurant();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "ImageForRestaurant/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

    }
}
