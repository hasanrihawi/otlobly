using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using Otlobli.DataAccess;
using Otlobli.Infrastructure;
using Otlobli.Model;

namespace Otlobli.Controllers
{
    public class WebsiteInfoController : BaseApiController
    {
        // GET api/WebsiteInfo/Search
        [Authorize(Roles = RolesNames.WebsiteAdmin)]
        [HttpGet]
        public IHttpActionResult Search([FromUri]SearchCriteria searchCriteria)
        {
            try
            {
                var pagedListResult = new WebsiteInfoService().Search(searchCriteria);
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

        // GET api/WebsiteInfo/Get
        [HttpGet]
        [Authorize(Roles = RolesNames.AnyAdmin)]
        public IHttpActionResult Get(string id)
        {
            try
            {
                Guid resId;
                if (!Guid.TryParse(id, out resId))
                {
                    ModelState.AddModelError("id", "WebsiteInfo id is required as a valid guid");
                    return ReturnValidatedResult(ModelState, HttpStatusCode.BadRequest);
                }

                var WebsiteInfo = new WebsiteInfoService().GetById(resId);
                return ReturnValidatedResult(WebsiteInfo);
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

        // POST api/WebsiteInfo/Add
        [HttpPost]
        [Authorize(Roles = RolesNames.Admins)]
        public IHttpActionResult Add(WebsiteInfo WebsiteInfo)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ReturnValidatedResult(ModelState);

                new WebsiteInfoService().AddNew(WebsiteInfo);
                return ReturnValidatedResult(WebsiteInfo);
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

        // POST api/WebsiteInfo/Update
        [HttpPost]
        [Authorize(Roles = RolesNames.AdminsAndOwner)]
        public IHttpActionResult Update(WebsiteInfo WebsiteInfo)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ReturnValidatedResult(ModelState);

                new WebsiteInfoService().Update(WebsiteInfo);
                return ReturnValidatedResult(WebsiteInfo);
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

        // DELETE api/WebsiteInfo/Delete/5
        [HttpPost]
        [Authorize(Roles = RolesNames.WebsiteAdmin)]
        public IHttpActionResult Delete([FromBody]string id)
        {
            try
            {
                Guid parsedId;
                if (!Guid.TryParse(id, out parsedId))
                {
                    ModelState.AddModelError("id", "WebsiteInfo id is required as a valid guid");
                    return ReturnValidatedResult(ModelState, HttpStatusCode.BadRequest);
                }

                new WebsiteInfoService().DeleteById(parsedId);
                return ReturnValidatedResult(HttpStatusCode.OK);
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