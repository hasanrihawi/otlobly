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
        public IHttpActionResult GetRestaurants()
        {
            return null;
        }

        // DELETE api/Restaurant/5
        [HttpPost]
        [Authorize(Roles = RolesNames.WebsiteAdmin)]
        public IHttpActionResult Delete(int id)
        {
            //CurrentUser.GetUserId();
            return Ok();
        }

        // POST api/Restaurant/Add
        [HttpPost]
        [Authorize(Roles = RolesNames.WebsiteAdmins)]
        public IHttpActionResult Add([FromBody]string value)
        {
            var result = ReturnValidatedResult(new Restaurants(), new List<MetaData>
            {
                new MetaData()
                {
                    Key = "TotalRecords",
                    Value = "300",
                },
                new MetaData()
                {
                    Key = "TotalDisplayRecords",
                    Value = "30",
                },
            }, new List<Error>()
            {
                new Error()
                {
                    Message = "Error Saving data",
                    StackTrace = "an exception occured, unauthurized access",
                },
                new Error()
                {
                    Message = "Error Saving data",
                    StackTrace = "an exception occured, unauthurized access",
                },
            }, null);
            return result;
            //return Created(new Uri("http://localhost/OtlobliApi"), new Restaurants());
        }

        // POST api/Restaurant/Add
        [HttpPost]
        [Authorize(Roles = RolesNames.AnyAdmin)]
        public IHttpActionResult Update([FromBody]string value)
        {
            return Created(new Uri(""), new Restaurants());
        }

        // GET api/Restaurant/Get
        [HttpGet]
        [Authorize(Roles = RolesNames.AnyAdmin)]
        public IHttpActionResult Get(int id)
        {
            //return NotFound();
            //return BadRequest();
            //return ReturnValidatedResult();
            //return Created();
            //return Ok();
            //return Unauthorized();
            return null;
        }
    }
}