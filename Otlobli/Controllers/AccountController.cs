using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNet.Identity;
using Otlobli.Infrastructure;
using Otlobli.Model;

namespace Otlobli.Controllers
{
    public class AccountsController : BaseApiController
    {
        [Authorize(Roles = "Admin")]
        public IHttpActionResult GetUsers()
        {
            try
            {
                var users = AppUserManager.Users.ToList().Select(u => u.GetUserReturnModel(AppUserManager));
                return ReturnValidatedResult(users);
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(default(IHttpActionResult), null, new List<Error>() {new Error()
                {
                    Message = ex.Message,
                    StackTrace=ex.StackTrace,
                }});
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IHttpActionResult> GetUser(string id)
        {
            //Only SuperAdmin or Admin can delete users (Later when implement roles)
            var user = await AppUserManager.FindByIdAsync(Guid.Parse(id));
            if (user != null)
                return Ok(user.GetUserReturnModel(AppUserManager));
            return NotFound();
        }

        [Authorize(Roles = "Admin")]
        [Route("user/{username}")]
        public async Task<IHttpActionResult> GetUserByName(string username)
        {
            //Only SuperAdmin or Admin can delete users (Later when implement roles)
            var user = await AppUserManager.FindByNameAsync(username);
            if (user != null)
                return Ok(user.GetUserReturnModel(AppUserManager));
            return NotFound();
        }

        [AllowAnonymous]
        public async Task<IHttpActionResult> CreateUser(CreateUserBindingModel createUserModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ReturnValidatedResult(ModelState);

                var user = new User()
                {
                    UserName = createUserModel.Username,
                    Email = createUserModel.Email,
                    FirstName = createUserModel.FirstName,
                    LastName = createUserModel.LastName,
                    CreatedDateTime = DateTime.Now.Date,
                };

                await AppUserManager.CreateAsync(user, createUserModel.Password);

                string code = await AppUserManager.GenerateEmailConfirmationTokenAsync(user.Id);

                var callbackUrl = new Uri(Url.Link("ConfirmEmailRoute", new { userId = user.Id, code = code }));

                await AppUserManager.SendEmailAsync(user.Id,
                    "Confirm your account",
                    $"Please confirm your account by clicking <a href=\"{callbackUrl}\">here</a>");

                return ReturnValidatedResult(user.GetUserReturnModel(AppUserManager));
            }
            catch (Exception ex)
            {
                return ReturnValidatedResult(default(IHttpActionResult), null, new List<Error>() {new Error()
                {
                    Message = ex.Message,
                    StackTrace=ex.StackTrace,
                }});
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("ConfirmEmail", Name = "ConfirmEmailRoute")]
        public async Task<IHttpActionResult> ConfirmEmail(string userId = "", string code = "")
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
            {
                ModelState.AddModelError("", "User Id and Code are required");
                return BadRequest(ModelState);
            }

            IdentityResult result = await AppUserManager.ConfirmEmailAsync(new Guid(userId), code);

            if (result.Succeeded)
                return Ok();
            return ReturnValidatedResult(result);
        }

        [Authorize]
        [Route("ChangePassword")]
        public async Task<IHttpActionResult> ChangePassword(ChangePasswordBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            IdentityResult result = await AppUserManager.ChangePasswordAsync(new Guid(User.Identity.GetUserId()), model.OldPassword, model.NewPassword);

            if (!result.Succeeded)
                return ReturnValidatedResult(result);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [Route("user/{id:guid}")]
        public async Task<IHttpActionResult> DeleteUser(string id)
        {
            //Only SuperAdmin or Admin can delete users (Later when implement roles)
            var appUser = await AppUserManager.FindByIdAsync(new Guid(id));

            if (appUser != null)
            {
                IdentityResult result = await AppUserManager.DeleteAsync(appUser);
                if (!result.Succeeded)
                    return ReturnValidatedResult(result);
                return Ok();
            }

            return NotFound();

        }

        [Authorize(Roles = "Admin")]
        [Route("user/{id:guid}/roles")]
        [HttpPut]
        public async Task<IHttpActionResult> AssignRolesToUser([FromUri] string id, [FromBody] string[] rolesToAssign)
        {
            var appUser = await AppUserManager.FindByIdAsync(new Guid(id));
            if (appUser == null)
                return NotFound();

            var currentRoles = await AppUserManager.GetRolesAsync(appUser.Id);
            var rolesNotExists = rolesToAssign.Except(AppRoleManager.Roles.Select(x => x.Name)).ToArray();

            if (rolesNotExists.Any())
            {
                ModelState.AddModelError("", $"Roles '{string.Join(",", rolesNotExists)}' does not exixts in the system");
                return BadRequest(ModelState);
            }

            IdentityResult removeResult = await AppUserManager.RemoveFromRolesAsync(appUser.Id, currentRoles.ToArray());

            if (!removeResult.Succeeded)
            {
                ModelState.AddModelError("", "Failed to remove user roles");
                return BadRequest(ModelState);
            }

            IdentityResult addResult = await AppUserManager.AddToRolesAsync(appUser.Id, rolesToAssign);

            if (!addResult.Succeeded)
            {
                ModelState.AddModelError("", "Failed to add user roles");
                return BadRequest(ModelState);
            }

            return Ok();

        }

    }
}