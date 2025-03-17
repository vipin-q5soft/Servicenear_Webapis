using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class WhatsappMessageStatusPayloadParam
    {

        public string channelId { get; set; }
        public string channelType { get; set; }
        public WhatsappRecipient recipient { get; set; }
        public WhatsappMessageType whatsapp { get; set; }
    }

    public class WhatsappRecipient
    {
        public string name { get; set; }
        public string phone { get; set; }
    }

    public class WhatsappMessageType
    {
        public string type { get; set; }
        public WhatsappTemplate template { get; set; }
    }

    public class WhatsappTemplate
    {
        public string templateName { get; set; }
        public WhatsappBodyValues bodyValues { get; set; }
    }

    public class WhatsappBodyValues
    {
        public string name { get; set; }
        public string variable_3 { get; set; }
        public string variable_4 { get; set; }
        public string phone { get; set; }
        public string variable_6 { get; set; }
        public string shop_name { get; set; }
    }

}

