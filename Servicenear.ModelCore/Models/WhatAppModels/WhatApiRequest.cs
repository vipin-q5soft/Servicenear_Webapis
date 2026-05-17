using System;

namespace Servicenear.ModelCore.Models.WhatAppModels
{
    /// <summary>
    /// Model for WhatsApp API request
    /// </summary>
    public class WhatApiRequest
    {
        public string PhoneNumber { get; set; }
        public string TemplateId { get; set; }
        public string Placeholders { get; set; }


        public void ThrowIfNull()
        {
            if (string.IsNullOrEmpty(PhoneNumber))
            {
                throw new ArgumentException("PhoneNumber is required");
            }
            if (string.IsNullOrEmpty(TemplateId))
            {
                throw new ArgumentException("TemplateId is required");
            }

            if (string.IsNullOrEmpty(Placeholders))
            {
                throw new ArgumentException("Placeholders is required");
            }
        }
    }

    public class WhatApiRequestWithAppAuthParam : AppAuthParam
    {
        public string PhoneNumber { get; set; }
        public string OTP { get; set; }
        public string TemplateId { get; set; }
        public string Placeholders { get; set; }

        public string SellerGuid { get; set; }
        public string ApiUrl { get; set; }

    }
}
