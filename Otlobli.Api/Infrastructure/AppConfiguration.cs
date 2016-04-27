using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Otlobli.Infrastructure
{
    public static class AppConfiguration
    {
        public static string Get(string key, string defaultValue = null)
        {
            return string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings[key])
                ? defaultValue
                : ConfigurationManager.AppSettings[key];
        }
    }
}