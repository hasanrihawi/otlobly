using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Otlobli.Model
{
    public class UserRole : IdentityUserRole<Guid>
    {
        public UserRole()
        {
            Id = Guid.NewGuid();
        }
        [Key]
        public Guid Id { get; set; }

    }
}