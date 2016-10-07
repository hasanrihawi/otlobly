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
    public class SettingTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Setting_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Setting/Add", new Setting());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Setting_Return_Created()
        {
            var setting = new Setting()
            {
                Key ="ErrorsLogEmail",
                Value = "h.h@h.com",
            };
            var setting1 = new Setting()
            {
                Key = "ErrorsLogEmail",
                Value = "h.h@h.com",
            };
            var setting2 = new Setting()
            {
                Key = "ErrorsLogEmail",
                Value = "h.h@h.com",
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Setting/Add", setting);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "Setting/Add", setting1);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "Setting/Add", setting2);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Settings_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Setting/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Setting_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Setting/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Setting_Should_Return_Data()
        {
            var ress = await GetCallerService.getSettings();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Setting/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Setting_Should_Return_Created()
        {
            var ress = await GetCallerService.getSettings();
            var resToupdate = ress[0];
            resToupdate.Key = "KeyUpdated";
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Setting/Update", resToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Setting_Should_Return_OK()
        {
            var ress = await GetCallerService.getSettings();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Setting/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }


    }
}
