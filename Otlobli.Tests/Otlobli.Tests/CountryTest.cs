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
    public class CountryTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Country_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Country/Add", new CountryForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Country_Return_Created()
        {
            var response = await AddCallerService.AddValidCountry();
            var response1 = await AddCallerService.AddValidCountry();
            var response2 = await AddCallerService.AddValidCountry();

            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Countrys_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Country/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Country_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Country/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Country_Should_Return_Data()
        {
            var ress = await GetCallerService.getCountrys();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Country/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Country_Should_Return_Created()
        {
            var ress = await GetCallerService.getCountrys();
            var resToupdate = ress[0];
            resToupdate.NameEnglish = "NameUpdated";
            var resFinal = AutoMapping.DefaultInstanse.Map<CountryForReturn>(resToupdate);
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Country/Update", resFinal);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

    }
}
