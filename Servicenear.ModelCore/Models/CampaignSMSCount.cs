using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class CampaignSMSCount
    {
        public int SMSCredit { get; set; }
        public int TotalSent { get; set; }
        public int Pending { get; set; }
    }
}
