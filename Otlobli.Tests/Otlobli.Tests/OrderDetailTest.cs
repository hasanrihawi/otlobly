using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using NUnit.Framework;
using Otlobli.Model;
using Assert = NUnit.Framework.Assert;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Otlobli.Tests
{
    [TestFixture]
    public class OrderDetailTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_OrderDetail_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "OrderDetail/Add", new OrderDetailForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_OrderDetail_Return_Created()
        {
            var response = await AddCallerService.AddValidOrderDetail();
            var response1 = await AddCallerService.AddValidOrderDetail();
            var response2 = await AddCallerService.AddValidOrderDetail();

            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_OrderDetails_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "OrderDetail/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_OrderDetail_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "OrderDetail/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_OrderDetail_Should_Return_Data()
        {
            var ress = await GetCallerService.getOrderDetails();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "OrderDetail/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_OrderDetail_Should_Return_Created()
        {
            var ress = await GetCallerService.getOrderDetails();
            var resToupdate = ress[0];
            resToupdate.Count = 2;
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "OrderDetail/Update", resToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_OrderDetail_Should_Return_OK()
        {
            var ress = await GetCallerService.getOrderDetails();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "OrderDetail/Delete", new DeleteCriteria() { Id = ress[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
      
    }
}
