using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Subscription
{
    public class SubscriptionMasterDto
    {
        public int ID { get; set; }
        public int BzID { get; set; }
        public string FeatureName { get; set; }
        public string Conditions { get; set; }
        public bool IsActive { get; set; }
        public string Costing { get; set; }
    }

}