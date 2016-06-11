using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Otlobli.Hubs
{
    public static class ConnectionManager
    {
        public static readonly ConnectionMapping<string> Connections = new ConnectionMapping<string>();
    }
}