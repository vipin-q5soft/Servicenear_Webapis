using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class OrderModelForThirdpartyBilling
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public string BillNo { get; set; }
        public string OrderNumber { get; set; }
        public int TotalAmount { get; set; }
        public int FinalPrice { get; set; }
        public string OrderStatus { get; set; }
        public string PaymentStatus { get; set; }
    }
}
