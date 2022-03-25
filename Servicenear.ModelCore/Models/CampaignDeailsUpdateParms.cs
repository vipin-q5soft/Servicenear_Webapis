using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public   class CampaignDeailsUpdateParms
    {
        public IEnumerable<CustomerDetailsParams> selectedCustomers { get; set; }
        public IEnumerable<CustomerDetailsParams> removedCustomers { get; set; }
        public SMSCampaignHeader header { get; set; }
    }
}
