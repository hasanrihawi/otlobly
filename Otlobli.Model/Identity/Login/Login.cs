using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Otlobli.Model
{
    public class Login : IdentityUserLogin<Guid>
    {

    }
}