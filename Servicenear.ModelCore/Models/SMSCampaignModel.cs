using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class SMSCampaignModel
    {
        public int ID { get; set; }
        public string CampaignName { get; set; }
        public string MessageDetails { get; set; }
        public string CampaignDate { get; set; }
        public int SentCount { get; set; }
        public int DeliveredCount { get; set; }
        public string CampaignStatus { get; set; }
    }
}
