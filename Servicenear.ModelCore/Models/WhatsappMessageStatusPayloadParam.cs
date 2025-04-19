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
        public object bodyValues { get; set; }
    }

    public class WhatsappJobUpateTemplateBodyValues
    {
        public string name { get; set; }
        public string job_number { get; set; }
        public string job_status { get; set; }
        public string phone { get; set; }
        public string passcode { get; set; }
        public string branch_name { get; set; }
        public string branch_place { get; set; }
    }

}

