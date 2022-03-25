using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class ShopPaymentModel
    {
        public string CollectedBy { get; set; }
        public DateTime CollectedOn { get; set; }
        public int NoOfJobs { get; set; }
        public float Amount { get; set; }
       public string JobsIDs { get; set; }
    }
}
