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

namespace Otlobli.Tests
{
    [TestFixture]
    public class MealTest : InMemoryTest
    {
        public static string serverUrl = "http://localhost/OtlobliApi/api/";

        [Test]
        public async Task Add_UnValid_Meal_Return_BadRequest()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Add", new MealForAdd());
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task Add_Valid_Meal_Return_Created()
        {
            var response = await AddCallerService.AddValidMeal();
            var response1 = await AddCallerService.AddValidMeal();
            var response2 = await AddCallerService.AddValidMeal();
            var response3 = await AddCallerService.AddValidMeal();

            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Seach_Meals_Should_Return_All()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Meal/Search");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Not_Valid_Meal_Should_Return_NotFound()
        {
            var response = await HttpClient.GetAsync(serverUrl + "Meal/Get?id=9F9A78B3-00B0-44C5-B6E1-2C668977EE6E");
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetByID_Valid_Meal_Should_Return_Data()
        {
            var ress = await GetCallerService.getMeals();
            var response = await HttpClient.GetAsync(string.Format("{0}{1}", serverUrl, "Meal/Get?id=" + ress[0].Id));
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task Update_Valid_Meal_Should_Return_Created()
        {
            var items = await GetCallerService.getMeals();
            var itemToupdate = items[0];
            itemToupdate.NameEnglish = "Pizza Updated";
            //var itemFinal = AutoMapping.Instanse.Map<MealForReturn>(itemToupdate);
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Update", itemToupdate);
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [Test]
        public async Task Delete_Not_Valid_Meal_Should_Return_NotFound()
        {
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Delete", new DeleteCriteria() { Id = new Guid("F8F56CE2-AB65-4732-B98E-CAED51CD5D00") });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task Delete_Valid_Meal_Should_Return_OK()
        {
            var items = await GetCallerService.getMeals();
            var response = await HttpClient.PostAsJsonAsync(serverUrl + "Meal/Delete", new DeleteCriteria() { Id = items[0].Id });
            Debug.Print(response.Content.ReadAsStringAsync().Result);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
