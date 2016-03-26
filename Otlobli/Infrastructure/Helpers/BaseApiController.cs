using System.Net.Http;
using System.Web.Http;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Otlobli.Infrastructure.MessagingModel;

namespace Otlobli.Infrastructure
{
    public class BaseApiController : ApiController
    {
        private readonly UserManager _appUserManager = null;
        protected UserManager AppUserManager 
            => _appUserManager ?? Request.GetOwinContext().GetUserManager<UserManager>();


        private readonly RoleManager _appRoleManager = null;
        protected RoleManager AppRoleManager 
            => _appRoleManager ?? Request.GetOwinContext().GetUserManager<RoleManager>();


        private Mapper _mapper;
        protected Mapper Mapper 
            => _mapper ?? (_mapper = new Mapper(AppUserManager));


        protected IHttpActionResult GetErrorResult(IdentityResult result)
        {
            if (result == null)
                return InternalServerError();

            if (!result.Succeeded)
            {
                if (result.Errors != null)
                    foreach (string error in result.Errors)
                        ModelState.AddModelError("", error);

                // No ModelState errors are available to send, so just return an empty BadRequest.
                if (ModelState.IsValid)
                    return BadRequest();

                return BadRequest(ModelState);
            }

            return null;
        }
    }
}