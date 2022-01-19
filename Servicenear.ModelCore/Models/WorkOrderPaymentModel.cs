using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class WorkOrderPaymentModel
    {
        public string Manufacture { get; set; }
        public string ID { get; set; }
        public string WorkStatus { get; set; }
        public string IMEI { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string StatusColour { get; set; }
        public string ShopName { get; set; }
        public string ShopContact { get; set; }
        public string WorkCode { get; set; }
        public string InternalWorkCode { get; set; }
        public string BranchName { get; set; }
        public float ApprovedAmount { get; set; }
        public float Cost { get; set; }
        public float Payment { get; set; }
        public float Discount { get; set; }
        public float Balance { get; set; }
        public string ContactNo { get; set; }
        public string ContactPerson { get; set; }
        public DateTime CreatedOn { get; set; }
        public float PartsCost { get; set; }
    }
}
