
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Business.Shared.sms
{
    public class SmsService : INotificationService
    {
        readonly string _apiUrl;
        // readonly string _XApiKey;
        readonly string _number;
        public SmsService(string api, string mobileNumber)
        {
            if (String.IsNullOrEmpty(api))
                throw new ArgumentNullException("The api url is null or empty");

            _apiUrl = api;
            _number = mobileNumber;
        }
        //public SmsService(string api, string mobileNumber, string XApiKey)
        //{
        //    if (String.IsNullOrEmpty(api))
        //        throw new ArgumentNullException("The api url is null or empty");
        //    _XApiKey = XApiKey;
        //    _apiUrl = api;
        //    _number = mobileNumber;
        //}
        public bool SendSms(string mobileNumber, string message, string XApiKey)
        {
            if (string.IsNullOrEmpty(mobileNumber))
                throw new ArgumentNullException();
            //  WebRequest request = WebRequest.Create(_apiUrl);



            var webRequest = WebRequest.Create(_apiUrl);
            if (webRequest != null)
            {
                webRequest.Method = "GET";
                webRequest.Timeout = 12000;
                webRequest.ContentType = "application/json";
                //string XApiKey = System.Configuration.ConfigurationManager.AppSettings["XApiKey"].ToString();
                webRequest.Headers.Add("X-Api-Key", XApiKey);
                webRequest.UseDefaultCredentials = true;
                webRequest.PreAuthenticate = true;
                webRequest.Credentials = CredentialCache.DefaultCredentials;
                //  System.Net.WebResponse response = webRequest.GetResponse();
                using (System.IO.Stream s = webRequest.GetResponse().GetResponseStream())
                {
                    using (System.IO.StreamReader sr = new System.IO.StreamReader(s))
                    {
                        var jsonResponse = sr.ReadToEnd();
                        //File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString() + DateTime.Now.ToString("ddMMyyyy")+".txt", "Json Response" + jsonResponse);
                        return true;
                        // Console.WriteLine(String.Format("Response: {0}", jsonResponse));
                    }
                }
            }
            // HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //if (response.StatusCode == HttpStatusCode.OK)
            //{
            //    response.Close();
            //}
            return false;
        }

        public string SendSms(string XApiKey)
        {
            //if (string.IsNullOrEmpty(mobileNumber))
            //    throw new ArgumentNullException();
            //  WebRequest request = WebRequest.Create(_apiUrl);



            var webRequest = WebRequest.Create(_apiUrl);
            if (webRequest != null)
            {
                webRequest.Method = "GET";
                webRequest.Timeout = 12000;
                webRequest.ContentType = "application/json";
                //string XApiKey = System.Configuration.ConfigurationManager.AppSettings["XApiKey"].ToString();
                webRequest.Headers.Add("X-Api-Key", XApiKey);
                webRequest.UseDefaultCredentials = true;
                webRequest.PreAuthenticate = true;
                webRequest.Credentials = CredentialCache.DefaultCredentials;
                //  System.Net.WebResponse response = webRequest.GetResponse();
                using (System.IO.Stream s = webRequest.GetResponse().GetResponseStream())
                {
                    using (System.IO.StreamReader sr = new System.IO.StreamReader(s))
                    {
                        var jsonResponse = sr.ReadToEnd();
                        return jsonResponse;
                        // Console.WriteLine(String.Format("Response: {0}", jsonResponse));
                    }
                }
            }
            // HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //if (response.StatusCode == HttpStatusCode.OK)
            //{
            //    response.Close();
            //}
            return null;
        }
        public bool SendSms(string mobileNumber, string message)
        {
            if (string.IsNullOrEmpty(mobileNumber))
                throw new ArgumentNullException();
            WebRequest request = WebRequest.Create(_apiUrl);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            if (response.StatusCode == HttpStatusCode.OK)
            {
                response.Close();
                return true;
            }
            return false;

        }
        public bool Notify(string message, string XAPIKey)
        {
            return SendSms(_number, message, XAPIKey);
        }
        public bool Notify(string message)
        {
            return SendSms(_number, message);
        }
        public string NotifyCampaign(string XAPIKey)
        {
            return SendSms(XAPIKey);
        }
    }
}
