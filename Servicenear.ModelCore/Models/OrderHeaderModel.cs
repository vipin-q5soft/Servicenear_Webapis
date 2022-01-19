using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class OrderHeaderModel
    {
       public int  OrderID { get; set; }
        public int UserID { get; set; }
        public string BillNo { get; set; }
        public float TotalAmount { get; set; }
        public DateTime ExpDeliveryDate { get; set; }
        public string DeliveryType { get; set; }
        public string CustomerName { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryPlace { get; set; }
        public string DeliveryLandMark { get; set; }
        public string DeliveryPincode { get; set; }
        public string OrderStatus { get; set; }
        public DateTime CreatedOn { get; set; }
        public string StudentName { get; set; }
        public string CustomerPhone { get; set; }
        public string Udf { get; set; }
    }
}
