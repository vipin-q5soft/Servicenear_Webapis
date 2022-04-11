using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace Servicenear.SuperadminAPI.DomainModels
{

    interface IShortUrlService
    {
        /// <summary>
        /// Create ShortenUrl
        /// </summary>
        /// <param name="longUrl">The longUrl</param>
        /// <returns>shortnUrl</returns>
        Task<string> ShortenUrl(string longUrl);
    }

    public class ShortUrlService : IShortUrlService
    {
        readonly List<string> urlproviders;

        public ShortUrlService(List<string> urlproviders)
        {
            if (urlproviders == null || urlproviders.Count < 1)
                throw new Exception("Shorten Services is undefined");
            this.urlproviders = urlproviders;
        }

        public async Task<string> ShortenUrl(string longUrl)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
                throw new ArgumentNullException("LongUrl is null or empty");
            try
            {
                foreach (var urlProvider in urlproviders)
                {
                    string shortApi = urlProvider.Replace('#', '&');
                    string providerUrlWithContent = string.Format(shortApi, longUrl);

                    try
                    {
                        string result = await GetShortUrl(providerUrlWithContent);

                        var finalshorturl = string.Empty;
                        var job = JObject.Parse(result);
                        if (job["data"]["expand"] == null)
                        {

                            return finalshorturl = (string)job["data"]["url"];

                        }
                    }
                    catch (Exception)
                    {
                    }

                }
                return longUrl;
            }
            catch (Exception)
            {

                return longUrl;
            }
        }


        private async Task<string> GetShortUrl(string uri)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream))
            {

                return await reader.ReadToEndAsync();
            }
        }

    }


}