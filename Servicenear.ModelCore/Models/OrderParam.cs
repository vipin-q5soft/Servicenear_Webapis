using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class OrderParam
    {
        public int UserID { get; set; }
        public string BillNo { get; set; }
        public int TotalAmount { get; set; }
        public DateTime ExpDeliveryDate { get; set; }
        public string DeliveryType { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryPlace { get; set; }
        public string DeliveryLandMark { get; set; }
        public string DeliveryPincode { get; set; }
        public string OrderStatus { get; set; }
        public string OrderDetails { get; set; }
        public int CreatedBy { get; set; }
        public int ItemsCount { get; set; }
        public int DirectBuyNo { get; set; }
        public string JobNumber { get; set; }
        public int SellerID { get; set; }
        public bool DirectOrder { get; set; }
        public bool IsUsedDevice { get; set; }
    }
}
