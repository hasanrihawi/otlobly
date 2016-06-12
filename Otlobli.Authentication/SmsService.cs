using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json.Linq;
using Otlobli.Model;

namespace Otlobli.Authentication
{
    public class SmsService : IIdentityMessageService
    {
        public async Task SendAsync(IdentityMessage identityMessage)
        {
            try
            {
                if (AppConfiguration.Get("smsService:Mode") == "Fake")
                {
                    File.WriteAllText(@"C:\ProgramData\SmsCode.txt", identityMessage.Body);
                }
                else
                {
                    string url = string.Format("https://www.asr3sms.com/sms/api/sendsms.php?username={0}&password={1}&message={2}&numbers={3}&sender={4}&unicode=e&return=json",
                        "msjarbou", "saleh4488", identityMessage.Body, identityMessage.Destination, "otloblee");

                    using (var httpClient = new HttpClient())
                    {
                        var response = await httpClient.GetAsync(new Uri(url));
                        response.EnsureSuccessStatusCode();

                        var responseString = await response.Content.ReadAsStringAsync();
                        var jObject = JObject.Parse(responseString);
                        string errorCode = jObject.GetValue("Code").ToString();
                        //TODO: if not 100 then log the error code
                        string messageIs = jObject.GetValue("MessageIs").ToString();
                    }
                }
            }
            catch (Exception)
            {

            }
            await Task.FromResult(0);
        }

        //private static async Task<string> GetResponse(string url)
        //{
        //    var httpClient = new HttpClient();

        //    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml");
        //    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Encoding", "gzip, deflate");
        //    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 6.2; WOW64; rv:19.0) Gecko/20100101 Firefox/19.0");
        //    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Charset", "ISO-8859-1");

        //    var response = await httpClient.GetAsync(new Uri(url));

        //    response.EnsureSuccessStatusCode();
        //    using (var responseStream = await response.Content.ReadAsStreamAsync())
        //    using (var decompressedStream = new GZipStream(responseStream, CompressionMode.Decompress))
        //    using (var streamReader = new StreamReader(decompressedStream))
        //    {
        //        return streamReader.ReadToEnd();
        //    }
        //}
    }
}