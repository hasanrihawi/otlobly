using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Otlobli.Model
{
    public class ConfirmPhoneNumber
    {
        public Guid UserId { get; set; }
        public string Code { get; set; }
    }
}
