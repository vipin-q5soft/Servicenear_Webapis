using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public  class DeliveryReportData
    {
        public string status { get; set; }
       public string total { get; set; }
        public int pages { get; set; }
        public int current { get; set; }
        public List<KeyValuePair<string,DeliveryReportCampReport>> report { get; set; }
    }
}
