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
    public class CouponTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async void Add_UnValid_Coupon_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", new Coupon());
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
        public async void Add_Valid_Coupon_Return_Created()
        {
            var Coupon = new Coupon()
            {
                
            };
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", Coupon);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async void Seach_Coupons_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Coupon/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void Seach_Summary_Coupons_Should_Return_All_Summaries()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Coupon/SearchSummary");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void GetByID_Not_Valid_Coupon_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Coupon/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async void GetByID_Valid_Coupon_Should_Return_Data()
        {
            var ress = await getCoupons();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Coupon/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async void Update_Valid_Coupon_Should_Return_Created()
        {
            var item = await getCoupons();
            var itemToupdate = item[0];
            itemToupdate.Code = "KeyUpdated";
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Update",itemToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async void Delete_Valid_Coupon_Should_Return_OK()
        {
            var ress = await getCoupons();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Delete", new DeleteCriteria() { Id = ress[0].Id } );
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        private async Task<List<Coupon>> getCoupons()
        {
            var resResponse = await HttpClient.GetAsync(serverUrl + "Coupon/Search");
            var data = resResponse.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(data);
            List<Coupon> summaries = JsonConvert.DeserializeObject<List<Coupon>>(jsonResponse.result.ToString());
            return summaries;
        }
    }
}
