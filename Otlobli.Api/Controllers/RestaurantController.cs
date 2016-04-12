using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using Otlobli.Infrastructure;
using Otlobli.Model;
using Otlobli.Services;

namespace Otlobli.Controllers
{
    public class RestaurantController : BaseApiController
    {
        // GET api/Restaurant/Search
        [Authorize(Roles = RolesNames.WebsiteAdmin)]
        [HttpGet]
        public IHttpActionResult Search(SearchCriteria searchCriteria)
        {
            try
            {
                var pagedListResult = new RestaurantService().Search(searchCriteria);
                return ReturnValidatedResult(pagedListResult);
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(new Error()
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                });
            }
        }

        // GET api/Restaurant/GetAllSummary
        [AllowAnonymous]
        [HttpGet]
        public IHttpActionResult SearchSummary(SearchCriteria searchCriteria)
        {
            try
            {
                var pagedListResult = new RestaurantService().SearchSummary(searchCriteria);
                return ReturnValidatedResult(pagedListResult);
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(new Error()
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                });
            }
        }

        // GET api/Restaurant/Get
        [HttpGet]
        [Authorize(Roles = RolesNames.AnyAdmin)]
        public IHttpActionResult Get(string id)
        {
            try
            {
                Guid resId;
                if (!Guid.TryParse(id, out resId))
                {
                    ModelState.AddModelError("id", "Resturant id is required as a valid guid");
                    return ReturnValidatedResult(ModelState, HttpStatusCode.BadRequest);
                }

                var resturant = new RestaurantService().GetById(id);
                return ReturnValidatedResult(resturant);
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(new Error()
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                });
            }
        }

        // POST api/Restaurant/Add
        [HttpPost]
        [Authorize(Roles = RolesNames.Admins)]
        public IHttpActionResult Add(Restaurant restaurant)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ReturnValidatedResult(ModelState);

                var resturant = new RestaurantService().AddNew(restaurant);
                return ReturnValidatedResult(resturant);
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(new Error()
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                });
            }
        }

        // POST api/Restaurant/Update
        [HttpPost]
        [Authorize(Roles = RolesNames.AdminsAndOwner)]
        public IHttpActionResult Update(Restaurant restaurant)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ReturnValidatedResult(ModelState);

                var resturant = new RestaurantService().Update(restaurant);
                return ReturnValidatedResult(resturant);
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(new Error()
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                });
            }
        }

        // DELETE api/Restaurant/Delete/5
        [HttpPost]
        [Authorize(Roles = RolesNames.WebsiteAdmin)]
        public IHttpActionResult Delete(string id)
        {
            try
            {
                Guid resId;
                if (!Guid.TryParse(id, out resId))
                {
                    ModelState.AddModelError("id", "Resturant id is required as a valid guid");
                    return ReturnValidatedResult(ModelState, HttpStatusCode.BadRequest);
                }

                var resturant = new RestaurantService().DeleteById(id);
                return ReturnValidatedResult(resturant);
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(new Error()
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                });
            }
        }
    }
}