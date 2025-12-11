using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Shared.sms
{
    /// <summary>
    /// Notification Service
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Notify
        /// </summary>
        /// <param name="message">The message to be notified</param>
        /// <returns>return true if it success</returns>
        bool NotifySMS(string ContactNo, string Message, string TemplateId, int Type);
        string GenerateANDSendOTP(string PhoneNumber, bool SendSMS, string BranchName, string OTPMessage, string TemplateId);
        int GenerateRandomNo();
        bool IsValidWhatsAppNumber(string phone);
        string NormalizeWhatsAppNumber(string number);
        //bool Notify(string message,string XAPIKey);
        //string NotifyCampaign(string XAPIKey);
    }
}
