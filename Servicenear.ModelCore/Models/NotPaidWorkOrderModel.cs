using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class NotPaidWorkOrderModel
    {
        public string Manufacture { get; set; }
        public string ID { get; set; }
        public string BranchID { get; set; }
        public string IMEI { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStatus { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastChangedDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string ContactPerson { get; set; }
        public string StatusColour { get; set; }
        public string MaxServiceCost { get; set; }
        public string ShopName { get; set; }
        public string PaymentStatus { get; set; }
        public string PartialPayment { get; set; }
        public string WorkCode { get; set; }
    }
}
