using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace Otlobli.Model
{
    public class UserForReturnSummary
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateTime JoinDate { get; set; }
        public IList<string> Roles { get; set; }
    }
}