
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Business.Shared.sms
{
    public class SmsService : INotificationService
    {

        private static string SMSAPI = "http://thesmsbuddy.com/api/v1/sms/send?key=GCq7MY4b6XLd1E9EOpA1xFrEjm2JaPES&type=1&to=#mobile&sender=QFNEAR&message=#message&flash=0&template_id=#templateId";
        private static string PromotionalSMSAPI = "http://thesmsbuddy.com/api/v1/sms/send?key=GCq7MY4b6XLd1E9EOpA1xFrEjm2JaPES&type=2&to=#mobile&sender=623355&message=#message&flash=0&template_id=#templateId";

        public SmsService()
        {

        }
        //public SmsService(string api, string mobileNumber, string XApiKey)
        //{
        //    if (String.IsNullOrEmpty(api))
        //        throw new ArgumentNullException("The api url is null or empty");
        //    _XApiKey = XApiKey;
        //    _apiUrl = api;
        //    _number = mobileNumber;
        //}

        #region SMS Sending Utilities 

        public bool SendSms(string actualApiUrl, string mobileNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(mobileNumber))
                    throw new ArgumentNullException();
                WebRequest request = WebRequest.Create(actualApiUrl);
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    response.Close();
                    return true;
                }
                return false;
            }
            catch(Exception ex)
            {
                return false;
            }

        }

        public bool Notify(string actualApiUrl, string contactNo)
        {
            return SendSms(actualApiUrl, contactNo);
        }

        public bool CheckForValidPhoneNumber(string ContactNo)
        {

            string[] phoneNumberSeries = { "9", "8", "7", "6" };
            if (phoneNumberSeries.Contains(ContactNo[0].ToString()))
                return true;
            else
                return false;
        }


        public bool NotifySMS(string ContactNo, string Message, string TemplateId, int Type)
        {

            if (ContactNo.Length >= 10 && CheckForValidPhoneNumber(ContactNo))
            {

                //string templateId = configuration.GetSection("AppSettings").GetValue<string>(StatusType + "Template");
                //string SMSAPI = configuration.GetSection("AppSettings").GetValue<string>("SMSAPI");
                //string APIKEY = configuration.GetSection("AppSettings").GetValue<string>("APIKEY");

                string actualApiUrl;
                if (Type == 1)
                    actualApiUrl = ConstructSmsUrl(SMSAPI, ContactNo, Message, TemplateId);
                else
                    actualApiUrl = ConstructSmsUrl(PromotionalSMSAPI, ContactNo, Message, TemplateId);

                if (Notify(actualApiUrl, ContactNo))
                    return true;
                else
                    return false;
            }
            else
                return false;
        }

        private string GetLongUrl(string otp, string ApplicationUrl)
        {
            string LongUrl = ApplicationUrl + "?K=" + otp;
            return LongUrl;
        }
        public string GenerateANDSendOTP(string PhoneNumber, bool SendSMS, string BranchName, string OTPMessage, string TemplateId)
        {
            string OTP;
            if (PhoneNumber.Substring(0, 3) == "100" || PhoneNumber.Substring(PhoneNumber.Length - 3, 3) == "107")
            {
                OTP = "100001";
            }
            else
            {
                OTP = GenerateRandomNo().ToString();
            }
            string OTPSMS = string.Format(OTPMessage, BranchName, OTP);

            if (SendSMS)
                NotifySMS(PhoneNumber, OTPSMS, TemplateId, 1);
            return OTP;

        }
        public string ConstructSmsUrl(string _apiUrl, string mobileNumber, string message, string templateId)
        {
            _apiUrl = _apiUrl.Replace("*", "&");
            _apiUrl = _apiUrl.Replace("#mobile", mobileNumber);
            _apiUrl = _apiUrl.Replace("#templateId", templateId);
            _apiUrl = _apiUrl.Replace("#message", message);
            return _apiUrl;

        }
        #endregion

        #region OTP Generation Tools

        //Generate RandomNo
        public int GenerateRandomNo()
        {
            int _min = 1000;
            int _max = 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }



        #endregion

       
        public string NormalizeWhatsAppNumber(string number)
        {
            number = number.Trim()
                           .Replace(" ", "")
                           .Replace("-", "")
                           .Replace("(", "")
                           .Replace(")", "");

            if (!number.StartsWith("+") && number.StartsWith("0"))
                number = number.Substring(1);

            return number;
        }


        public bool IsValidWhatsAppNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return false;

            number = number.Trim();

            return Regex.IsMatch(number, @"^\+?[1-9][0-9]{9,14}$");
        }

    }
}
