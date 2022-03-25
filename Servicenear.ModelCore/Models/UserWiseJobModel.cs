using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
 public   class UserWiseJobModel
    {
      public float  JobCost { get; set; }
        public string Status{ get; set; }
        public string Name{ get; set; }
        public string Username{ get; set; }
        public string Manufacture { get; set; }
        public string ModelName { get; set; }
        public string WorkCaption { get; set; }
        public string WorkStatus { get; set; }
        public string WorkDescription { get; set; }
        public DateTime DeliveryDate { get; set; }
        public float MaxServiceCost { get; set; }
        public string PaymentStatus { get; set; }
        public string IMEI { get; set; }
        public string WorkCode { get; set; }
        public string StatusColour { get; set; }
        public int BranchID { get; set; }
        public int UserID { get; set; }


    }
}
