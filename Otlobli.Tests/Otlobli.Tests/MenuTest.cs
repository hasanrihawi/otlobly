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
    public class MenuTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Menu_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Add", new MenuForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Menu_Return_Created()
        {
            var response = await AddCallerService.AddValidMenu();
            var response1 = await AddCallerService.AddValidMenu();
            var response2 = await AddCallerService.AddValidMenu();

            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Menus_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Menu/Search?RestaurantId=fde440f8-860f-4691-96be-516f4fc16c34");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Menu_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Menu/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Menu_Should_Return_Data()
        {
            var ress = await GetCallerService.getMenus();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Menu/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Menu_Should_Return_Created()
        {
            var items = await GetCallerService.getMenus();
            var itemToupdate = items[0];
            itemToupdate.NameEnglish = "Pizza Updated";
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Update", itemToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Not_Valid_Menu_Should_Return_NotFound()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Delete", new DeleteCriteria() {Id = new Guid("F8F56CE2-AB65-4732-B98E-CAED51CD5D00") });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Menu_Should_Return_OK()
        {
            var items = await GetCallerService.getMenus();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Delete", new DeleteCriteria() { Id = items[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

    }
}
