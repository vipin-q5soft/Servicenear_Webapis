using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class ShopOutstandingList
    {
        public string Manufacture { get; set; }
        public string WorkCode { get; set; }
        public string ShopName { get; set; }
        public float AdvanceServiceCost { get; set; }
        public float MaxServiceCost { get; set; }
        public float ServiceCost { get; set; }
        public string PaymentStatus { get; set; }
        public float PartialPayment { get; set; }
        public string IMEI { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStatus { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ContactPerson { get; set; }
        public string StatusColour { get; set; }
        public DateTime ShopReceivedDate { get; set; }
    }
}
