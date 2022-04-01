//using PaperlessBilling.NotificationService.NotificationService;
//using PaperlessBilling.NotificationService.SmsService;
using Business.Shared.sms;
using Business.Shared.Serialization;

using System;

using System.IO;
using System.Net.Http;
using Servicenear.ModelCore.Models;
using Microsoft.Extensions.Configuration;

//using UtilitiesAPI.NotificationService;

namespace Servicenear.UtilitesApi.DomainModels
{
    public class Sms
    {

        const int maxMessageLength = 160;
        public static IConfiguration configuration { get; set; }
        public Sms(IConfiguration config)
        {
            configuration = config;
        }

        public bool SendSms(string ContactNo, string message, string StatusType)
        {
            if (ContactNo.Length < 10)
                throw new ArgumentNullException("Invalid Phone Number");
            if (string.IsNullOrEmpty(ContactNo) || string.IsNullOrEmpty(message))
                throw new ArgumentNullException("Phone number or message is empty");

            //if (message.Length > maxMessageLength)
            //{
            //    throw new ArgumentOutOfRangeException("Max message length exceeded");
            //}

            bool ISMSSent = Convert.ToBoolean(configuration.GetSection("AppSettings").GetValue<string>("ISMSSent"));
            File.WriteAllText(configuration.GetSection("AppSettings").GetValue<string>("LogPath") + DateTime.Now.ToString("ddMMyyyy") + ".txt", "Sms Sending ISSMS" + ISMSSent);
            if (ISMSSent)
            {
                string templateId = configuration.GetSection("AppSettings").GetValue<string>(StatusType + "Template"); 
                string APIKEY = configuration.GetSection("AppSettings").GetValue<string>("APIKEY");
              
                string actualApiUrl = "";
          
                    string SMSAPI = configuration.GetSection("AppSettings").GetValue<string>("SMSAPI"); 
                    var urlFactory = new SmsUrlFactory(SMSAPI);
                    actualApiUrl = urlFactory.ConstructSmsUrl(ContactNo, message, templateId);
             
                INotificationService smsService = new SmsService(actualApiUrl, ContactNo);
                File.WriteAllText(configuration.GetSection("AppSettings").GetValue<string>("LogPath") + DateTime.Now.ToString("ddMMyyyy") + ".txt", "actualApiUrl" + actualApiUrl);
                // return smsService.Notify(message);
                return smsService.Notify(message, APIKEY);

            }
            else
                return false;
        }
        public SMSResponse SendCampaignSms(string PhoneNumbers, string message)
        {

            if (string.IsNullOrEmpty(PhoneNumbers) || string.IsNullOrEmpty(message))
                throw new ArgumentNullException("Phone number or message is empty");



            //  bool ISMSSent = Convert.ToBoolean(ConfigurationManager.AppSettings["ISMSSent"]);
            //if (ISMSSent)
            //{
            string SMSAPI = configuration.GetSection("AppSettings").GetValue<string>("PromotionalSMSAPI");
            string templateId = configuration.GetSection("AppSettings").GetValue<string>("PromotionalTemplate");
            string APIKEY = configuration.GetSection("AppSettings").GetValue<string>("APIKEY"); 
            var urlFactory = new SmsUrlFactory(SMSAPI);
            string actualApiUrl = urlFactory.ConstructSmsUrl(PhoneNumbers, message, templateId);
            INotificationService smsService = new SmsService(actualApiUrl, PhoneNumbers);
            var jsonRespone = smsService.NotifyCampaign(APIKEY);
            var smsResponse = JsonSeralization.DeSeralize<SMSResponse>(jsonRespone);

            //SMSResponse smsResponse = new SMSResponse();
            //SMSReturnData data = new SMSReturnData();
            //data.campid = "058ee89743a5";
            //data.count = 1;
            //data.date = DateTime.Now.ToString("yyyy/MM/dd");
            //data.smslen = 20;
            //data.status = "sent";
            //smsResponse.data = data;
            //smsResponse.status = "Ok";
            return smsResponse;
            //}
            //else
            //    return null;
        }

        
    }
}