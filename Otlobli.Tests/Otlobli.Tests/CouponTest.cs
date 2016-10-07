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
    public class CouponTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Coupon_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Add", new CouponForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Coupon_Return_Created()
        {
            var response = await AddCallerService.AddValidCoupon();
            var response1 = await AddCallerService.AddValidCoupon();
            var response2 = await AddCallerService.AddValidCoupon();

            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Coupons_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Coupon/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Coupon_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Coupon/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Coupon_Should_Return_Data()
        {
            var ress = await GetCallerService.getCoupons();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Coupon/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Check_Un_Valid_Coupon_Should_Return_BadRequest()
        {
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Coupon/CheckValidity?CouponCode=o23jjh"));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Coupon_Should_Return_Created()
        {
            var coupons = await GetCallerService.getCoupons();
            var couponToupdate = coupons[0];
            couponToupdate.HitsCount = 3;
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Update", couponToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Coupon_Should_Return_OK()
        {
            var ress = await GetCallerService.getCoupons();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Coupon/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }



    }
}
