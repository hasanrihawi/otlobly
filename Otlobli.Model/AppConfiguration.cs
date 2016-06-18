using System.Configuration;

namespace Otlobli.Model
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