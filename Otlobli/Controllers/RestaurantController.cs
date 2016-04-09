using System;
using System.Collections.Generic;
using System.Web.Http;
using Otlobli.Infrastructure;
using Otlobli.Model;

namespace Otlobli.Controllers
{
    public class RestaurantController : BaseApiController
    {
        // GET api/Restaurant/GetRestaurants
        [Authorize(Roles = RolesNames.WebsiteAdmin)]
        [HttpGet]
        public IHttpActionResult GetAll()
        {
            return null;
        }

        // GET api/Restaurant/Get
        [HttpGet]
        [Authorize(Roles = RolesNames.AnyAdmin)]
        public IHttpActionResult Get(int id)
        {
            return null;
        }

        // POST api/Restaurant/Add
        [HttpPost]
        [Authorize(Roles = RolesNames.Admins)]
        public IHttpActionResult Add(Restaurants restaurant)
        {
            var result = ReturnValidatedResult(new Restaurants());
            return result;
        }

        // POST api/Restaurant/Add
        [HttpPost]
        [Authorize(Roles = RolesNames.AdminsAndOwner)]
        public IHttpActionResult Update(Restaurants restaurant)
        {
            return Created(new Uri(""), new Restaurants());
        }

        // DELETE api/Restaurant/5
        [HttpPost]
        [Authorize(Roles = RolesNames.WebsiteAdmin)]
        public IHttpActionResult Delete(int id)
        {
            //CurrentUser.GetUserId();
            return Ok();
        }

    }
}