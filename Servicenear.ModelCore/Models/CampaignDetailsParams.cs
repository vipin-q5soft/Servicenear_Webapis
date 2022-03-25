using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class CampaignDetailsParams
    {
        public IEnumerable<CustomerDetailsParams> details { get; set; }
        public SMSCampaignHeader header { get; set; }
    }
}
