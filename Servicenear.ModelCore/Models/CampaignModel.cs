using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class CampaignModel
    {
        public int CampaignID { get; set; }
        public string MessageDetails { get; set; }
        public string PhoneNumbers { get; set; }
        public string CustomerIDs { get; set; }

        public void Validate()
        {
            if (CampaignID < 1)
                throw new ArgumentException("CampaignID null or empty");

            if (string.IsNullOrEmpty(MessageDetails))
                throw new ArgumentException("MessageDetails is empty");


            if (string.IsNullOrEmpty(PhoneNumbers))
                throw new ArgumentException("PhoneNumbers is empty");


            if (string.IsNullOrEmpty(CustomerIDs))
                throw new ArgumentException("CustomerIDs is empty");


        }
    }
}
