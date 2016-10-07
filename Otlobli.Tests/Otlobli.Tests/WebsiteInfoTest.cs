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
    public class WebsiteInfoTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_WebsiteInfo_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "WebsiteInfo/Add", new WebsiteInfo());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_WebsiteInfo_Return_Created()
        {
            var websiteInfo = new WebsiteInfo()
            {
                Key = "Owner",
                ValueEnglish = "Mohammad Jarbouh",
                ValueArabic = "محمد جربوع",
            };
            var websiteInfo1 = new WebsiteInfo()
            {
                Key = "Owner",
                ValueEnglish = "Mohammad Jarbouh",
                ValueArabic = "محمد جربوع",
            };
            var websiteInfo2 = new WebsiteInfo()
            {
                Key = "Owner",
                ValueEnglish = "Mohammad Jarbouh",
                ValueArabic = "محمد جربوع",
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "WebsiteInfo/Add", websiteInfo);
            var response1 = await HttpClient.PostAsJsonAsync(serverUrl + "WebsiteInfo/Add", websiteInfo1);
            var response2 = await HttpClient.PostAsJsonAsync(serverUrl + "WebsiteInfo/Add", websiteInfo2);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_WebsiteInfos_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "WebsiteInfo/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_WebsiteInfo_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "WebsiteInfo/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_WebsiteInfo_Should_Return_Data()
        {
            var ress = await GetCallerService.getWebsiteInfos();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "WebsiteInfo/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_WebsiteInfo_Should_Return_Created()
        {
            var ress = await GetCallerService.getWebsiteInfos();
            var resToupdate = ress[0];
            resToupdate.Key = "KeyUpdated";
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "WebsiteInfo/Update", resToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_WebsiteInfo_Should_Return_OK()
        {
            var ress = await GetCallerService.getWebsiteInfos();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "WebsiteInfo/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
