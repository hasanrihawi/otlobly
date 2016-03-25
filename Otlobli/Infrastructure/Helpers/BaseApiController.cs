using System.Net.Http;
using System.Web.Http;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Otlobli.Infrastructure.MessagingModel;

namespace Otlobli.Infrastructure
{
    public class BaseApiController : ApiController
    {
        private Mapper _modelFactory;
        private UserManager _AppUserManager = null;
        private RoleManager _AppRoleManager = null;

        protected UserManager AppUserManager
        {
            get
            {
                return _AppUserManager ?? Request.GetOwinContext().GetUserManager<UserManager>();
            }
        }

        protected RoleManager AppRoleManager
        {
            get
            {
                return _AppRoleManager ?? Request.GetOwinContext().GetUserManager<RoleManager>();
            }
        }

        protected Mapper Mapper
        {
            get
            {
                if (_modelFactory == null)
                    _modelFactory = new Mapper(AppUserManager);
                return _modelFactory;
            }
        }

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