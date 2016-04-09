using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http;
using Microsoft.Owin;
using Newtonsoft.Json.Serialization;
using Otlobli.Authentication;
using Owin;

[assembly: OwinStartup(typeof(Otlobli.Startup))]

namespace Otlobli
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            HttpConfiguration httpConfig = new HttpConfiguration();

            OAuthConfigurations.ConfigureOAuthTokenGeneration(app);

            OAuthConfigurations.ConfigureOAuthTokenConsumption(app);

            app.UseCors(Microsoft.Owin.Cors.CorsOptions.AllowAll);

            app.UseWebApi(httpConfig);

        }
    }
}
