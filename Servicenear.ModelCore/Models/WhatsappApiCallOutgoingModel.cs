using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class WhatsappApiCallOutgoingModel : SellerAuthParam
    {
        public string apiKey { get; set; }
        public string apiSecret { get; set; }
        public string accountId { get; set; }
        public string channelId { get; set; }
        public string customerName { get; set; }
        public string customerContact { get; set; }
        public int userID { get; set; }
        public string templateName { get; set; }
        public string templateProvider { get; set; }
        public string requestCallFrom { get; set; }
        public string templateBodyParams { get; set; }
        public dynamic bodyParameterValuesDynamicObject { get; set; }
        public string bodyParameterValues { get; set; }
        public bool callToActionEnabled { get; set; }
        public string callToActionValues { get; set; }
    }
}
