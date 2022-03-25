using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public  class SMSCampaignHeader
    {
        public int CampaignID { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int BranchID { get; set; }
        public string BranchName { get; set; }
    }
}
