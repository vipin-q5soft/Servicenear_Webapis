using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class CampaignEditParams
    {
        public IEnumerable<CustomerDetailsParams> details { get; set; }
        public SMSCampaignHeaderEditModel header { get; set; }
    }
}
