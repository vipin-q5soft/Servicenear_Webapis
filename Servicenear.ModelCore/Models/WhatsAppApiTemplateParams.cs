using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class WhatsAppApiTemplateParams
    {
        public string apiKey { get; set; }
        public string apiSecret { get; set; }
        public string accountId { get; set; }
        public string channelId { get; set; }
        public List<WhatsAppApiTemplate> templates { get; set; }
    }

    public class WhatsAppApiTemplate
    {
        public string templateFor { get; set; }
        public string templateName { get; set; }
        public string bodyParams { get; set; }
        public bool isButtons { get; set; }
        public string buttonParams { get; set; }
    }
}
