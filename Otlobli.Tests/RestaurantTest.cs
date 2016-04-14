using System;
using System.Net;
using System.Net.Http;
using NUnit.Framework;
using Otlobli.Model;
using Assert = NUnit.Framework.Assert;

namespace Otlobli.Tests
{
    [TestFixture]
    public class RestaurantTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async void UnValidRestaurant()
        {
            var result = await HttpClient.PostAsJsonAsync(serverUrl + "Restaurant/Add", new Restaurant());
            Assert.AreEqual(HttpStatusCode.BadRequest, result.StatusCode);


            //    //Assert.NotNull(response);
            //    var result = response.Result.StatusCode;
            //    var result2 = await response.Result.Content.ReadAsAsync<dynamic>();
            //    Console.WriteLine((object)result2);

            //var body = response.Content.ReadAsStringAsync().Result;
            //Assert.That(body, Is.StringContaining("5"));
            //Assert.That(response.IsSuccessStatusCode, Is.False);
            //Assert.That(body, Is.StringContaining("The request is invalid."));
        }
    }
}
