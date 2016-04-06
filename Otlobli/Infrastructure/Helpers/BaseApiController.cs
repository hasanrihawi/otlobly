using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using Microsoft.AspNet.Identity.Owin;
using Otlobli.Authentication;

namespace Otlobli.Infrastructure
{
    public class BaseApiController : ApiController
    {
        private readonly UserManager appUserManager = null;
        protected UserManager AppUserManager
            => appUserManager ?? Request.GetOwinContext().GetUserManager<UserManager>();


        private readonly RoleManager appRoleManager = null;
        protected RoleManager AppRoleManager
            => appRoleManager ?? Request.GetOwinContext().GetUserManager<RoleManager>();


        private Mapper mapper;
        protected Mapper Mapper
            => mapper ?? (mapper = new Mapper(AppUserManager));


        private IIdentity currentUser;
        protected IIdentity CurrentUser
            => currentUser ?? (currentUser = RequestContext.Principal.Identity);


        protected IHttpActionResult ReturnValidatedResult<T>(T result, IList<MetaData> metaData = null, IList<Error> errors = null)
        {
            var modelState = result as ModelStateDictionary;
            if (modelState != null)
            {
                return new ResultWithMetaData<T>(Request, HttpStatusCode.BadRequest, default(T), metaData,
                    modelState.Select(item => new Error()
                    {
                        Message = item.Key,
                        StackTrace = (item.Value.Errors.FirstOrDefault() ?? new ModelError("unknown")).ErrorMessage.ToString()
                    }).ToList());
            }

            // general state
            var method = Request.Method.Method;
            HttpStatusCode status;
            if (result == null || (errors != null && errors.Any()))
                status = HttpStatusCode.InternalServerError;
            else if (method == HttpMethod.Post.Method)
                status = HttpStatusCode.Created;
            else if (method == HttpMethod.Delete.Method)
                status = HttpStatusCode.NoContent;
            else
                status = HttpStatusCode.OK;

            return new ResultWithMetaData<T>(Request, status, result, metaData, errors);
        }

    }
}