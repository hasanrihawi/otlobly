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
    public class MenuTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async void Add_UnValid_Menu_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Add", new Menu());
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
        public async void Add_Valid_Menu_Return_Created()
        {
            var Menu = new Menu()
            {

            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Add", Menu);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async void Seach_Menus_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Menu/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void Seach_Summary_Menus_Should_Return_All_Summaries()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Menu/SearchSummary");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void GetByID_Not_Valid_Menu_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Menu/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async void GetByID_Valid_Menu_Should_Return_Data()
        {
            var ress = await getMenus();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Menu/Get?id" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void Update_Valid_Menu_Should_Return_Created()
        {
            var ress = await getMenus();
            var resToupdate = ress[0];
            //resToupdate.Key = "KeyUpdated";
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Update", resToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async void Delete_Valid_Menu_Should_Return_OK()
        {
            var ress = await getMenus();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Menu/Delete", ress[0].Id.ToString());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        private async Task<List<Menu>> getMenus()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Menu/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<Menu> summaries = JsonConvert.DeserializeObject<List<Menu>>(jsonResponse.result.ToString());
            return summaries;
        }
    }
}
