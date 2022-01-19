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
        bool Notify(string message);
        bool Notify(string message,string XAPIKey);
        string NotifyCampaign(string XAPIKey);
    }
}
