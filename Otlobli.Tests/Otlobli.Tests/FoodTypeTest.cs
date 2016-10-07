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
    public class FoodTypeTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_FoodType_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Add", new FoodTypeForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_FoodType_Return_Created()
        {
            var FoodType = new FoodTypeForAdd()
            {
                NameArabic = "وجبات سريعة",
                NameEnglish = "Fast Food",
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Add", FoodType);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Add", FoodType);
            var response3 = await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Add", FoodType);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_FoodTypes_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "FoodType/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_FoodType_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "FoodType/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_FoodType_Should_Return_Data()
        {
            var ress = await GetCallerService.getFoodTypes();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "FoodType/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_FoodType_Should_Return_Created()
        {
            var ress = await GetCallerService.getFoodTypes();
            var resToupdate = ress[0];
            resToupdate.NameEnglish = "NameUpdated";
            var resFinal = AutoMapping.DefaultInstanse.Map<FoodTypeForReturn>(resToupdate);
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Update", resFinal);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Not_Valid_MenuCategory_Should_Return_NotFound()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Delete", new DeleteCriteria() { Id = new Guid("F8F56CE2-AB65-4732-B98E-CAED51CD5D00") });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_FoodType_Should_Return_OK()
        {
            var ress = await GetCallerService.getFoodTypes();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "FoodType/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
